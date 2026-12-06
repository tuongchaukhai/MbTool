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
        const uint WM_LBUTTONDOWN = 0x0201;
        const uint WM_LBUTTONUP = 0x0202;
        const uint WM_MOUSEWHEEL = 0X020A;

        Stopwatch watch = new Stopwatch();

        /////// DLL _ Send/PostMessage _ MakePARAM      
        #region DLL _ Send/PostMessage _ MakePARAM
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        private static int MakeLParam(int LoWord, int HiWord) { return (int)((HiWord << 16) | (LoWord & 0xffff)); }

        internal static IntPtr MAKEWPARAM(int direction, float multiplier, uint button)
        {
            int delta = (int)(SystemInformation.MouseWheelScrollDelta * multiplier);
            return (IntPtr)(((delta << 16) * Math.Sign(direction) | (ushort)button));
        }
        #endregion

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
        public async void Click(IntPtr hWnd, int x, int y)
        {

            int tempx = rd.Next(-5, 5);
            int tempy = rd.Next(-1, 1);
            int tempPos = MakeLParam(x +tempx , y +tempy);
            SendMessage(hWnd, WM_LBUTTONDOWN, 0x00000001, tempPos);
            SendMessage(hWnd, WM_LBUTTONUP, 0x00000000, tempPos);
        }
        #endregion
        /////// ScrollDown
        #region Scroll_Down
        public struct Rect
        {
            public int Left { get; set; }
            public int Top { get; set; }
            public int Right { get; set; }
            public int Bottom { get; set; }
        }

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);
        public void ScrollDown(IntPtr hWnd, int x, int y)
        {
            Rect rect = new Rect();
            GetWindowRect(hWnd, ref rect);
            int xx = rect.Left;
            int yy = rect.Top;
            int directionDown = -1;

            // Scrolls [Handle] down by 1/2 wheel rotation with Left Button pressed
            IntPtr wParam = MAKEWPARAM(directionDown, .9f, 0x0001);
            IntPtr lParam = (IntPtr)MakeLParam(xx + x, yy + y);

            PostMessage(hWnd, WM_MOUSEWHEEL, (int)wParam, (int)lParam);
        }
        #endregion


    }
}
