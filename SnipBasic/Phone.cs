using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Drawing;
using System.ComponentModel;


namespace SnipBasic
{
    public class PhoneModel : INotifyPropertyChanged
    {
        public Process Process { get; set; }
        public int ProcessId { get; set; }
        public string EmulatorId { get; set; }
        public string DisplayName { get; set; }
        public string WindowTitle { get; set; }
        public string AdbId { get; set; }
        public string Type { get; set; }
        private string _action;
        public string Action
        {
            get { return _action; }
            set
            {
                if (_action != value)
                {
                    _action = value;
                    OnproertyChanged("Action");
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnproertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TimerSet timerSet; //mỗi Phone đều có riêng các timer
        public IMGSearch imgSearch = new IMGSearch(); //..
        public Action action = new Action(); // ..
        public IntPtr hWnd = IntPtr.Zero;
        public Color targetColor = Color.FromArgb(171, 171, 171);
        public int clickcount, clickcountmax, y, violetaSound = 0, violeta, violetamax;
        public Point xpoint1, xpoint2, xpoint3, xpoint4, xpoint5, xpoint6, xpoint7, xpoint8;
        public SoundPlayer soundP = new SoundPlayer(@".musics\music.wav");
    }

    public class PhoneData 
    {
        public static ObservableCollection<PhoneModel> phoneList = new ObservableCollection<PhoneModel>(); //Mấy collection này là dùng để chứa tập hợp các <...> 

        public static string[] Types { get; } = new[]
        {
            "SNIP",
            "SNIP_1Line",
            "SNIP_TEST"
        };

        public void AddPhone()
        {
            var windows = EmulatorInputService.FindEmulatorWindows();
            var windowsToAdd = windows.Where(window => !phoneList.Any(phone => phone.hWnd == window.Handle));
            foreach (var window in windowsToAdd)
            {
                Process phoneProcess;
                try { phoneProcess = Process.GetProcessById(window.ProcessId); }
                catch { continue; }

                var phone = new PhoneModel
                {
                    Process = phoneProcess,
                    ProcessId = window.ProcessId,
                    EmulatorId = window.Target.Id,
                    DisplayName = String.IsNullOrWhiteSpace(window.Title) ? window.Target.DisplayName : window.Title,
                    WindowTitle = window.Title,
                    hWnd = window.Handle,
                    Type = GetPhoneType(window.Title),
                    Action = "START"
                };
                phone.timerSet = new TimerSet(phone);
                phoneList.Add(phone);
            }

            string GetPhoneType(string windowTitle)
            {
                switch (windowTitle)
                {
                    default: return "SNIP";
                }
            }
        }   
        public void RemovePhone()
        {
            var currentWindows = EmulatorInputService.FindEmulatorWindows();
            var phoneModelsNotRunning = phoneList.Where(phone =>
                !currentWindows.Any(window => window.Handle == phone.hWnd && window.ProcessId == phone.ProcessId)).ToList();

            phoneModelsNotRunning.ForEach(phone => phone.timerSet.TimerStopAll()); //mỗi cái trong phoneModelsNotRunning sẽ thực hiện TimerStop
            foreach (var phone in phoneModelsNotRunning)
            {
                phoneList.Remove(phone);
                phone.Process.Dispose();
            }
        }
    }
}
