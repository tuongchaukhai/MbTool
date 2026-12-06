using SnipBasic;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SnipBasic
{
    public class Action
    {
        Random rd = new Random();
        Stopwatch watch = new Stopwatch();

        /////// Click Trade Station
        //public int y;
        const int x = 250;
        public void ClickArmor(PhoneModel phone)  // or_ public void ClickTradeStation(string id)
        {
            // or_ ADBClick(id, x, y);
            //if (phone.found == true)
            //{
            //    return;
            //}
            phone.action.Click(phone.hWnd, x, phone.y);
            phone.y += 42;
            phone.clickcount++;
            if (phone.clickcount == phone.clickcountmax)
            {
                phone.clickcount = 0;
                phone.y -= phone.clickcountmax * 42;
            }
        }
        public void ClickOneBlock(PhoneModel phone)  // or_ public void ClickTradeStation(string id)
        {
            phone.action.Click(phone.hWnd, Setting.XClick, Setting.YClick);
        }
        public void ClickTest(PhoneModel phone)  // or_ public void ClickTradeStation(string id)
        {
            // or_ ADBClick(id, x, y);
            //if (phone.found == true)
            //{
            //    return;
            //}
            phone.action.Click(phone.hWnd, Setting.XClick, Setting.YClick);

        }

        /////// Check xem sẽ làm gì sau khi Login / Relog

        //public void CheckWhatToDo(PhoneModel phone)
        //{
        //    if (phone.Type.Contains("SNIP"))
        //    {
        //        phone.timerSet.timerTS.Start();
        //    }
        //}

        /////// Check xem sẽ làm gì khi trong TS

        //public void CheckWhatToDoInTS(PhoneModel phone)
        //{
        //    phone.clickcountmax = 7;
        //    phone.y = 240;
        //    phone.timerSet.timerSnipArmor.Start();
        //}


        /////// Gọi 3 timers bắt đầu Sip
        public void Snip(PhoneModel phone)
        {
            if(phone.Type == "SNIP_1Line")
            {
                phone.timerSet.timerCheckShop.Start();
                phone.timerSet.timerClickOneBlock.Start();
                phone.timerSet.timerCheckWhileSnip.Start();
            }else
            {
                phone.clickcount = 0;
                phone.y = 240;
                phone.timerSet.timerCheckShop.Start();
                phone.timerSet.timerClick.Start();
                phone.timerSet.timerCheckWhileSnip.Start();
                phone.timerSet.timerRefresh.Start();
            }

        }

        /////// Click
        #region Click
        public void Click(IntPtr hWnd, int x, int y)
        {

            int tempx = rd.Next(-5, 5);
            int tempy = rd.Next(-1, 1);
            int clickX = x + tempx, clickY = y + tempy;
            string details;
            bool sent = EmulatorInputService.TryClick(hWnd, clickX, clickY, out details);
            RuntimeLogService.Click(hWnd, clickX, clickY, sent, details);
        }
        #endregion
        /////// ScrollDown
        #region Scroll_Down
        public void ScrollDown(IntPtr hWnd, int x, int y)
        {
            int directionDown = -1;
            int delta = (int)(SystemInformation.MouseWheelScrollDelta * .9f);
            IntPtr wParam = new IntPtr(((delta << 16) * Math.Sign(directionDown) | (ushort)0x0001));
            EmulatorInputService.ScrollDown(hWnd, x, y, wParam);
        }
        #endregion


    }
}
