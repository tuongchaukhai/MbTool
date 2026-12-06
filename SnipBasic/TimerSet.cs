using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SnipBasic
{
    public class TimerSet
    {
        public DispatcherTimer timerGeneralCheck,
            timerCheckWhileSnip,
            timerSnipArmor,
            timerCheckShop,
            timerClick,
            timerClickOneBlock,
            timerBuy,
            timerCheckWhileBuy,
            timerRelog,
            timerTS,
            timerRelog60s,
            timerRefresh,
            timerTest,
            timerClickTest,
            timerVioleta,
            timerVioletaSound;

        private DispatcherTimer CreateTimer(EventHandler handler, int delayMilliseconds)
        {
            var timer = new DispatcherTimer();
            timer.Tick += handler;
            timer.Interval = TimeSpan.FromMilliseconds(delayMilliseconds);
            return timer;
        }

        Stopwatch watch = new Stopwatch();
        public TimerSet(PhoneModel phone)
        {
            timerGeneralCheck = CreateTimer((sender, e) => TimerGeneralCheck_Tick(sender, e, phone), 1500);
            timerRelog = CreateTimer((sender, e) => TimerRelog_Tick(sender, e, phone), 5000);
            timerRelog60s = CreateTimer((sender, e) => TimerRelog60s_Tick(sender, e, phone), 20000);
            timerTS = CreateTimer((sender, e) => TimerTS_Tick(sender, e, phone), 3000);
            timerCheckShop = CreateTimer((sender, e) => TimerCheckShop_Tick(sender, e, phone), /*33);*/ Setting.DelayCheckShop);
            timerClick = CreateTimer((sender, e) => TimerClick_Tick(sender, e, phone), Setting.DelayClick);
            timerClickOneBlock = CreateTimer((sender, e) => TimerClickOneBlock_Tick(sender, e, phone), Setting.DelayClick);
            timerBuy = CreateTimer((sender, e) => TimerBuy_Tick(sender, e, phone), Setting.DelayBuy);
            timerCheckWhileBuy = CreateTimer((sender, e) => TimerCheckWhileBuy_Tick(sender, e, phone), 3000);
            timerSnipArmor = CreateTimer((sender, e) => TimerSnipArmor_Tick(sender, e, phone), 3000);
            timerCheckWhileSnip = CreateTimer((sender, e) => TimerCheckWhileSnip_Tick(sender, e, phone), Setting.DelayCheckWhileSnip);
            timerRefresh = CreateTimer((sender, e) => TimerRefresh_Tick(sender, e, phone), 3600000*Setting.Refresh);
            timerTest = CreateTimer((sender, e) => TimerTest_Tick(sender, e, phone), 3000);
            timerClickTest = CreateTimer((sender, e) => TimerClickTest_Tick(sender, e, phone), Setting.DelayClick);
            timerVioleta = CreateTimer((sender, e) => TimerVioleta_Tick(sender, e, phone), 5000);
            timerVioletaSound = CreateTimer((sender, e) => TimerVioletaSound_Tick(sender, e, phone), 1000);
        }

        // Test Timer
        private void TimerTest_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            watch.Start();
            phone.imgSearch.Test(phone);
            watch.Stop();
            Console.WriteLine(watch.ElapsedMilliseconds);
            watch.Reset();
        }


        // GeneralCheck Timer
        private void TimerGeneralCheck_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.GeneralCheck(phone);          
        }

        // Relog Timer
        private void TimerRelog_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.Relog(phone);
        }
        private void TimerRelog60s_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.timerSet.timerRelog60s.Stop();
            phone.timerSet.timerRelog.Start();
        }

        //////// SNIP Timer
        #region Snip
        // Trade Station Timer
        private void TimerTS_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.TS(phone);
        }
        // CheckShop Timer
        private void TimerCheckShop_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            //watch.Start();
            phone.imgSearch.CheckShop(phone);
            //watch.Stop();
            //Console.WriteLine(watch.ElapsedMilliseconds);
           // watch.Reset();
        }
        // Click Timer
        private void TimerClick_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            /*watch.Start()*/
            phone.action.ClickArmor(phone); // or_ (phone.AdbId)
            //watch.Stop();
            //Console.WriteLine(watch.ElapsedMilliseconds);
            //watch.Reset();

        }
        private void TimerClickOneBlock_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.action.ClickOneBlock(phone); // or_ (phone.AdbId)

        }
        private void TimerRefresh_Tick(object sender, EventArgs e, PhoneModel phone)
        {

            phone.imgSearch.ClickXTrade(phone);

        }
        private void TimerClickTest_Tick(object sender, EventArgs e, PhoneModel phone)
        {

            phone.action.ClickTest(phone);

        }
        // Buy Timer
        private void TimerBuy_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.Buy(phone);
        }
        private void TimerCheckWhileBuy_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.CheckWhileBuy(phone);
        }
        // SnipArmor Timer
        private void TimerSnipArmor_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.SnipArmor(phone);
        }
        // CheckWhileSnip Timer
        private void TimerCheckWhileSnip_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.CheckWhileSnip(phone);
        }
        private void TimerVioleta_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.Violeta(phone);
        }
        private void TimerVioletaSound_Tick(object sender, EventArgs e, PhoneModel phone)
        {
            phone.imgSearch.VioletaSound(phone);

        }
        #endregion


        public void TimerStopAll()
        {
            timerGeneralCheck.Stop();
            timerCheckWhileSnip.Stop();
            timerSnipArmor.Stop();
            timerCheckShop.Stop();
            timerClick.Stop();
            timerClickOneBlock.Stop();
            timerBuy.Stop();
            timerCheckWhileBuy.Stop();
            timerRelog.Stop();
            timerTS.Stop();
            timerRelog60s.Stop();
            timerRefresh.Stop();
            timerTest.Stop();
            timerClickTest.Stop();
            timerVioleta.Stop();
            timerVioletaSound.Stop();
        }
    }
}