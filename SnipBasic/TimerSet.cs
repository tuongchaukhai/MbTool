using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SnipBasic
{
    /// <summary>One cancellable background scheduler per emulator tab.</summary>
    internal sealed class TabWorkerScheduler : IDisposable
    {
        private readonly object gate = new object();
        private readonly List<WorkerTimer> timers = new List<WorkerTimer>();
        private readonly SemaphoreSlim wake = new SemaphoreSlim(0, Int32.MaxValue);
        private readonly CancellationTokenSource shutdown = new CancellationTokenSource();
        private readonly Task worker;
        private bool disposed;

        public TabWorkerScheduler() { worker = Task.Run((Func<Task>)RunAsync); }

        public WorkerTimer Add(int intervalMilliseconds, Func<Task> callback)
        {
            var timer = new WorkerTimer(this, Math.Max(1, intervalMilliseconds), callback);
            lock (gate) timers.Add(timer);
            return timer;
        }

        internal void Start(WorkerTimer timer)
        {
            lock (gate)
            {
                if (disposed || timer.Enabled) return;
                timer.Enabled = true;
                timer.NextRunUtc = DateTime.UtcNow.AddMilliseconds(timer.IntervalMilliseconds);
            }
            Signal();
        }

        internal void Stop(WorkerTimer timer)
        {
            lock (gate) timer.Enabled = false;
            Signal();
        }

        internal bool IsEnabled(WorkerTimer timer) { lock (gate) return timer.Enabled; }

        private void Signal()
        {
            try { wake.Release(); } catch (SemaphoreFullException) { }
        }

        private async Task RunAsync()
        {
            var token = shutdown.Token;
            while (!token.IsCancellationRequested)
            {
                WorkerTimer due = null;
                var waitMilliseconds = Timeout.Infinite;
                lock (gate)
                {
                    var next = timers.Where(timer => timer.Enabled).OrderBy(timer => timer.NextRunUtc).FirstOrDefault();
                    if (next != null)
                    {
                        var remaining = next.NextRunUtc - DateTime.UtcNow;
                        if (remaining <= TimeSpan.Zero)
                        {
                            due = next;
                            // Mark in-flight; schedule from completion so slow scans cannot catch up in a burst.
                            next.NextRunUtc = DateTime.MaxValue;
                        }
                        else waitMilliseconds = Math.Max(1, (int)Math.Min(Int32.MaxValue, Math.Ceiling(remaining.TotalMilliseconds)));
                    }
                }

                if (due != null)
                {
                    try { await due.Callback().ConfigureAwait(false); }
                    catch (OperationCanceledException) { }
                    catch (Exception ex) { Trace.TraceError("Emulator tab worker ({0}) failed: {1}", due.Name, ex); }
                    lock (gate)
                    {
                        if (due.Enabled && due.NextRunUtc == DateTime.MaxValue)
                            due.NextRunUtc = DateTime.UtcNow.AddMilliseconds(due.IntervalMilliseconds);
                    }
                    continue;
                }

                try
                {
                    if (waitMilliseconds == Timeout.Infinite) await wake.WaitAsync(token).ConfigureAwait(false);
                    else await wake.WaitAsync(waitMilliseconds, token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { break; }
            }
        }

        public Task Completion { get { return worker; } }

        public void StopAll()
        {
            lock (gate) foreach (var timer in timers) timer.Enabled = false;
            Signal();
        }

        public void Dispose()
        {
            lock (gate)
            {
                if (disposed) return;
                disposed = true;
                foreach (var timer in timers) timer.Enabled = false;
            }
            shutdown.Cancel(); Signal();
        }
    }

    public sealed class WorkerTimer
    {
        private readonly TabWorkerScheduler owner;
        internal readonly int IntervalMilliseconds;
        internal readonly Func<Task> Callback;
        internal bool Enabled;
        internal DateTime NextRunUtc;
        internal string Name { get; set; }

        internal WorkerTimer(TabWorkerScheduler owner, int intervalMilliseconds, Func<Task> callback)
        { this.owner = owner; IntervalMilliseconds = intervalMilliseconds; Callback = callback; Name = "tab action"; }
        public bool IsEnabled { get { return owner.IsEnabled(this); } }
        public void Start() { owner.Start(this); }
        public void Stop() { owner.Stop(this); }
    }

    public sealed class TimerSet : IDisposable
    {
        public WorkerTimer timerGeneralCheck, timerCheckWhileSnip, timerSnipArmor, timerCheckShop,
            timerClick, timerClickOneBlock, timerBuy, timerCheckWhileBuy, timerRelog, timerTS,
            timerRelog60s, timerRefresh, timerTest, timerClickTest, timerVioleta, timerVioletaSound;

        private readonly TabWorkerScheduler scheduler;
        private readonly PhoneModel phoneModel;
        private readonly object operationGate = new object();
        private CancellationTokenSource activeOperation;
        private CancellationToken currentOperationToken = CancellationToken.None;
        public Task Completion { get { return scheduler.Completion; } }
        public CancellationToken CurrentOperationToken { get { lock (operationGate) return currentOperationToken; } }

        public TimerSet(PhoneModel phone)
        {
            phoneModel = phone;
            scheduler = new TabWorkerScheduler();
            timerGeneralCheck = Add("GeneralCheck", 1500, () => phone.imgSearch.GeneralCheck(phone));
            timerRelog = Add("Relog", 5000, () => phone.imgSearch.Relog(phone));
            timerRelog60s = Add("RelogDelay", 20000, () => { timerRelog60s.Stop(); timerRelog.Start(); return Task.CompletedTask; });
            timerTS = Add("TS", 3000, () => phone.imgSearch.TS(phone));
            timerCheckShop = Add("CheckShop", Setting.DelayCheckShop, () => phone.imgSearch.CheckShop(phone));
            timerClick = Add("Click", Setting.DelayClick, () => { phone.action.ClickArmor(phone); return Task.CompletedTask; });
            timerClickOneBlock = Add("ClickOneBlock", Setting.DelayClick, () => { phone.action.ClickOneBlock(phone); return Task.CompletedTask; });
            timerBuy = Add("Buy", Setting.DelayBuy, () => phone.imgSearch.Buy(phone));
            timerCheckWhileBuy = Add("CheckWhileBuy", 3000, () => phone.imgSearch.CheckWhileBuy(phone));
            timerSnipArmor = Add("SnipArmor", 3000, () => phone.imgSearch.SnipArmor(phone));
            timerCheckWhileSnip = Add("CheckWhileSnip", Setting.DelayCheckWhileSnip, () => phone.imgSearch.CheckWhileSnip(phone));
            timerRefresh = Add("Refresh", 3600000 * Setting.Refresh, () => phone.imgSearch.ClickXTrade(phone));
            timerTest = Add("Test", 3000, () => phone.imgSearch.Test(phone));
            timerClickTest = Add("ClickTest", Setting.DelayClick, () => { phone.action.ClickTest(phone); return Task.CompletedTask; });
            timerVioleta = Add("Violeta", 5000, () => phone.imgSearch.Violeta(phone));
            timerVioletaSound = Add("VioletaSound", 1000, () => phone.imgSearch.VioletaSound(phone));
        }

        private WorkerTimer Add(string name, int interval, Func<Task> callback)
        {
            var timer = scheduler.Add(interval, async () =>
            {
                var operation = new CancellationTokenSource();
                lock (operationGate) { activeOperation = operation; currentOperationToken = operation.Token; }
                try { await callback().ConfigureAwait(false); }
                catch (Exception ex) { RuntimeLogService.Error(phoneModel.DisplayName, name, ex.Message); throw; }
                finally
                {
                    lock (operationGate)
                    {
                        if (ReferenceEquals(activeOperation, operation))
                        {
                            activeOperation = null;
                            currentOperationToken = CancellationToken.None;
                        }
                    }
                    operation.Dispose();
                }
            });
            timer.Name = name; return timer;
        }

        public void TimerStopAll()
        {
            scheduler.StopAll();
            lock (operationGate) if (activeOperation != null) activeOperation.Cancel();
        }
        public void Dispose() { TimerStopAll(); scheduler.Dispose(); }
    }
}
