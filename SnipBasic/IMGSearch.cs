using Emgu.CV;
using Emgu.CV.Structure;
using SnipBasic;
//using Snip.Properties;
using System;
//using System.Collections.Generic;
//using System.Diagnostics;
using System.Drawing;
//using System.IO.Packaging;
using System.Runtime.InteropServices;
//using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;
using Emgu.CV.Cuda;
//using System.Windows.Documents;
//using System.Windows.Media;
//using System.Xml.Linq;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace SnipBasic
{
    public class IMGSearch : IDisposable
    {
        private Bitmap bitmapp;
        private Graphics captureGraphics;
        private readonly Dictionary<Size, CropBuffer> cropBuffers = new Dictionary<Size, CropBuffer>();
        private readonly LinkedList<Size> cropBufferLru = new LinkedList<Size>();
        private const int CropBufferLimit = 8;

        private sealed class CropBuffer : IDisposable
        {
            public Bitmap Bitmap { get; private set; }
            public Graphics Graphics { get; private set; }
            public CropBuffer(Size size) { Bitmap = new Bitmap(size.Width, size.Height); Graphics = Graphics.FromImage(Bitmap); }
            public void Dispose() { Graphics.Dispose(); Bitmap.Dispose(); }
        }
        private static Task Delay(PhoneModel phone, int milliseconds)
        {
            var token = phone.timerSet.CurrentOperationToken;
            token.ThrowIfCancellationRequested();
            return Task.Delay(milliseconds, token);
        }
        Stopwatch watch = new Stopwatch();
        public void SetAllCountZero(PhoneModel phone)
        {
            tempcount = 0;
            tempingame = 0;
            temprelog = 0;
            countTS = 0;
            countReadySnip = 0; phone.violetaSound = 0;
        }
        private async Task<bool> NormalSearchAndClick(PhoneModel phone, int x, int y, int xx, int yy, int xClick, int yClick, Image<Bgr, byte> imgSource,
                                       double accuracy, int delayTime) //bool rsTempInGame)
        {
            bool isFound = NormalSearch(phone.hWnd, x, y, xx, yy, imgSource, accuracy);
            if (isFound)
            {
                phone.action.Click(phone.hWnd, xClick, yClick);
                await Delay(phone, delayTime);
                //if (rsTempInGame) tempingame = 0;
            }
            return isFound;
            //var point = SearchReturn(phone.hWnd, x, y, xx, yy, imgSource, accuracy);
            //if (NormalSearch(phone.hWnd, x, y, xx, yy, imgSource, accuracy) == true)
            //{
            //    phone.action.Click(phone.hWnd, xClick, yClick);
            //    await Task.Delay(delayTime);
            //    //if (rsTempInGame) tempingame = 0;
            //    return true;
            //}
            //else return false;
        }
        private Task<bool> SearchReturnAndClick(PhoneModel phone, int x, int y, int xx, int yy, Image<Bgr, byte> imgSource, double accuracy)
        {
            var point = SearchReturn(phone.hWnd,x, y, xx, yy, imgSource, accuracy);
            if (point.X != -1)
            {
                phone.action.Click(phone.hWnd,point.X, point.Y);
                return Task.FromResult(true);
            }
            //await Task.Delay(1);
            return Task.FromResult(false);
        }

        //////// Test
        public async Task Test(PhoneModel phone)
        {
            if (NormalSearch(phone.hWnd, 110, 315, 210, 430, IMGSource.MapleIcon, 0.95) == true)
            {
                MessageBox.Show("Found");
                phone.action.Click(phone.hWnd, 150, 370);
                MessageBox.Show("Clicked)");
                MessageBox.Show(phone.hWnd.ToString());
            }
            await Delay(phone, 1);
        }

        //////// GENERAL_CHECK _ RELOG
        public async Task GeneralCheck(PhoneModel phone)
        {
            phone.timerSet.timerVioleta.Start();
            if (NormalSearch(phone.hWnd, 70, 155, 140, 200, IMGSource.FoundCheck, 0.96) == true)
            {
                await Delay(phone, 1);
                phone.timerSet.timerGeneralCheck.Stop();
                phone.clickcountmax = 7;
                phone.y = 240;
                phone.timerSet.timerSnipArmor.Start();
                return;
            }
            if (NormalSearch(phone.hWnd, 110, 315, 210, 430, IMGSource.MapleIcon, 0.95) == true)
            {
                phone.timerSet.timerGeneralCheck.Stop();
                phone.timerSet.timerRelog.Start();
                return;
            }
            if ((NormalSearch(phone.hWnd, 900, 85, 950, 155, IMGSource.InGame, 0.95) == true) || (NormalSearch(phone.hWnd, 710, 360, 755, 400, IMGSource.TSS, 0.95) == true) || (NormalSearch(phone.hWnd, 10, 75, 40, 105, IMGSource.InGameNLX, 0.9) == true))

            {
                phone.timerSet.timerGeneralCheck.Stop();
                phone.timerSet.timerTS.Start();
                return;
            }
        }

        //////// RELOG
        int temprelog, tempingame = 0;
        public async Task Relog(PhoneModel phone)
        {
            temprelog++;
            if ((temprelog > 86)
                || (NormalSearch(phone.hWnd, 465, 145, 545, 185, IMGSource.Patch, 0.95) == true))
            {
                phone.xpoint8 = SearchReturn(phone.hWnd, 380, 4, 700, 32, IMGSource.MapleIconBar, 0.85);
                if (phone.xpoint8.X != -1)
                {
                    phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                    await Delay(phone, 500);
                    phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                    phone.xpoint8 = new System.Drawing.Point(-1, -1);
                }
                temprelog = 0;
            }
            if (tempingame == 0)
            {
                await NormalSearchAndClick(phone, 450, 55, 510, 115, 480, 520, IMGSource.Update, 0.96, 100);
                await NormalSearchAndClick(phone, 430, 180, 530, 215, 480, 200, IMGSource.PlayGame, 0.95, 100);
                await NormalSearchAndClick(phone, 430, 140, 540, 195, 370, 435, IMGSource.Notice, 0.95, 100);
                if (await SearchReturnAndClick(phone, 110, 315, 210, 430, IMGSource.MapleIcon, 0.9)) return;
                if (await SearchReturnAndClick(phone, 910, 40, 955, 80, IMGSource.XThin, 0.8))
                {
                    temprelog = 0;
                    tempingame = 1;
                }
                if ((NormalSearch(phone.hWnd, 565, 455, 600, 490, IMGSource.ReadyNLX, 0.95) == true)
                    || (NormalSearch(phone.hWnd, 10, 75, 40, 105, IMGSource.InGameNLX, 0.9) == true))
                {
                    temprelog = 0;
                    tempingame = 1;
                }
                return;
            }
            if(tempingame == 1)
            {
                if (await SearchReturnAndClick(phone, 110, 315, 210, 430, IMGSource.MapleIcon, 0.9))
                {
                    temprelog = 0;
                    tempingame = 0;
                }
                if ((NormalSearch(phone.hWnd, 200, 450, 560, 520, IMGSource.Ready, 0.96) == true)
                        || (NormalSearch(phone.hWnd, 900, 85, 950, 155, IMGSource.InGame, 0.95) == true)
                        || (NormalSearch(phone.hWnd, 10, 75, 40, 105, IMGSource.InGameNLX, 0.9) == true)
                        || (NormalSearch(phone.hWnd, 565, 455, 600, 490, IMGSource.ReadyNLX, 0.95) == true))
                {
                    phone.action.Click(phone.hWnd, 490, 340);
                    tempingame = 2;
                }
                return;
            }
            if (tempingame >= 2)
            {
                await NormalSearchAndClick(phone, 400, 510, 500, 560, 840, 535, IMGSource.CharacterScreen, 0.96, 0);
                await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XThin, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XMedium, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XBig, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XLarge, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XIcon11, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XPackage1, 0.8);
                await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XPackage2, 0.8);
                await NormalSearchAndClick(phone, 440, 140, 520, 210, 485, 445, IMGSource.ButtonNewContent, 0.95, 250);
                await NormalSearchAndClick(phone, 340, 410, 400, 450, 370, 430, IMGSource.SkipTutorial, 0.95, 250);
                await NormalSearchAndClick(phone, 320, 290, 375, 355, 480, 430, IMGSource.ABresult, 0.96, 250);
                await NormalSearchAndClick(phone, 320, 300, 390, 370, 300, 425, IMGSource.Die2, 0.96, 250);
                await NormalSearchAndClick(phone, 280, 50, 420, 105, 860, 85, IMGSource.NewPlayer14Day, 0.96, 250);
                await NormalSearchAndClick(phone, 10, 40, 160, 95, 935, 65, IMGSource.Monthly, 0.96, 250);
                await NormalSearchAndClick(phone, 840, 65, 880, 103, 861, 85, IMGSource.Exit2, 0.95, 250); //Bảng Hot&New
                await NormalSearchAndClick(phone, 660, 100, 730, 175, 780, 160, IMGSource.PtInvitation, 0.95, 250);
                await NormalSearchAndClick(phone, 430, 140, 540, 195, 370, 435, IMGSource.Notice, 0.95, 250);   
                await NormalSearchAndClick(phone, 310, 145, 450, 195, 370, 435, IMGSource.AroundTheWorld, 0.95, 250);
                await NormalSearchAndClick(phone, 280, 60, 420, 110, 930, 60, IMGSource.Attend, 0.95, 250);
                await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd, 0.95, 250);
                await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd2, 0.95, 250);
                if ((NormalSearch(phone.hWnd, 900, 85, 950, 155, IMGSource.InGame, 0.95) == true)
                    || (NormalSearch(phone.hWnd, 10, 75, 40, 105, IMGSource.InGameNLX, 0.9) == true))
                {
                    tempingame++;
                    temprelog = 0;
                    if (tempingame >= 6)
                    {
                        tempingame = 0;
                        phone.timerSet.timerTS.Start();
                        phone.timerSet.timerRelog.Stop();
                        return;
                    }
                }
                if (NormalSearch(phone.hWnd, 420, 140, 480, 185, IMGSource.ExitGame, 0.96) == true)
                {
                    tempingame = 0;
                    phone.action.Click(phone.hWnd, 335, 430);
                    phone.timerSet.timerTS.Start();
                    phone.timerSet.timerRelog.Stop();
                    return;
                }
            }
        }
        //////// SNIP _ ALL _ IN _ HERE
        public async Task CheckShop(PhoneModel phone)
        {            
            if (NormalSearch(phone.hWnd, 640, 340, 665, 360, IMGSource.Found, 0.95) == false)
            {
                await Buy(phone);
                phone.timerSet.timerBuy.Start();
                phone.timerSet.timerCheckWhileBuy.Start();
                phone.timerSet.timerClick.Stop();
                phone.timerSet.timerClickOneBlock.Stop();
                phone.timerSet.timerCheckShop.Stop();
            }
            //if (phone.imgSearch.ColorisRGBexact(phone.hWnd, 650, 360, phone.targetColor) == false)  //
            //{
            //    Buy(phone);
            //    phone.timerSet.timerBuy.Start();
            //    phone.timerSet.timerCheckWhileBuy.Start();
            //    phone.timerSet.timerClick.Stop();
            //    phone.timerSet.timerCheckShop.Stop();
            //}
            //await Task.Delay(1);
        }
        public int tempcount;
        public async Task Buy(PhoneModel phone)
        {
            tempcount++;
            phone.action.Click(phone.hWnd, 530, 300);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 730, 515);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 650, 245);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 620, 385);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 620, 385);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 595, 450);
            await Delay(phone, 33);
            phone.action.Click(phone.hWnd, 595, 450);
            if (NormalSearch(phone.hWnd, 440, 410, 525, 440, IMGSource.Confirm, 0.96) == true)
            {
                phone.action.Click(phone.hWnd, 484, 428);
            }
        }
        public async Task CheckWhileSnip(PhoneModel phone)
        {
            if (tempcount < 50)
            {
                return;
            }
            else
            {
                if (NormalSearch(phone.hWnd, 110, 315, 210, 430, IMGSource.MapleIcon, 0.9) == true)
                {
                    tempcount = 0;
                    phone.timerSet.timerBuy.Stop();
                    phone.timerSet.timerCheckWhileBuy.Stop();
                    phone.timerSet.timerRefresh.Stop();
                    phone.timerSet.timerRelog60s.Start();
                    await Delay(phone, 200);
                    return;
                }
                if (NormalSearch(phone.hWnd, 465, 145, 545, 185, IMGSource.Patch, 0.95) == true)
                {
                    tempcount = 0;
                    phone.timerSet.timerBuy.Stop();
                    phone.timerSet.timerCheckWhileBuy.Stop();
                    phone.timerSet.timerClick.Stop();
                    phone.timerSet.timerClickOneBlock.Stop();
                    phone.timerSet.timerCheckShop.Stop();
                    phone.timerSet.timerRefresh.Stop();
                    phone.xpoint8 = SearchReturn(phone.hWnd, 380, 4, 700, 32, IMGSource.MapleIconBar, 0.85);
                    if (phone.xpoint8.X != -1)
                    {
                        phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                        await Delay(phone, 500);
                        phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                        phone.xpoint8 = new System.Drawing.Point(-1, -1);
                    }
                    phone.timerSet.timerRelog60s.Start();
                    await Delay(phone, 200);
                    return;
                }
                await NormalSearchAndClick(phone, 660, 100, 730, 175, 780, 160, IMGSource.PtInvitation, 0.95, 250);
                await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd, 0.95, 250);
                await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd2, 0.95, 250);
                if ((NormalSearch(phone.hWnd, 710, 360, 755, 400, IMGSource.TSS, 0.95) == true)
                    || (NormalSearch(phone.hWnd, 825, 505, 855, 550, IMGSource.Setting, 0.95) == true)
                    || (NormalSearch(phone.hWnd, 10, 75, 40, 105, IMGSource.InGameNLX, 0.9) == true)
                    || (NormalSearch(phone.hWnd, 900, 85, 950, 155, IMGSource.InGame, 0.95) == true))
                {
                    tempcount = 0;
                    phone.timerSet.timerBuy.Stop();
                    phone.timerSet.timerCheckWhileBuy.Stop();
                    phone.timerSet.timerClick.Stop();
                    phone.timerSet.timerClickOneBlock.Stop();
                    phone.timerSet.timerCheckShop.Stop();
                    phone.timerSet.timerRefresh.Stop();
                    phone.timerSet.timerTS.Start();
                    return;
                }
                else if (NormalSearch(phone.hWnd, 50, 40, 180, 90, IMGSource.TradeStation, 0.96) == true)
                {
                    tempcount = 0;
                    phone.timerSet.timerBuy.Stop();
                    phone.timerSet.timerSnipArmor.Start();
                    return;
                }
                if ((NormalSearch(phone.hWnd, 50, 40, 180, 90, IMGSource.TradeStation, 0.96) == false)
                    && (NormalSearch(phone.hWnd, 710, 360, 755, 400, IMGSource.TSS, 0.95) == false)
                    && tempcount >= 50)
                {
                    if (phone.timerSet.timerBuy.IsEnabled)
                    {
                        phone.timerSet.timerBuy.Stop();
                    }
                    await SearchReturnAndClick(phone, 770, 32, 960, 300, IMGSource.XThin, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 960, 300, IMGSource.XMedium, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 960, 300, IMGSource.XBig, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 960, 300, IMGSource.XLarge, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 900, 300, IMGSource.XIcon11, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 900, 300, IMGSource.XPackage1, 0.8);
                    await SearchReturnAndClick(phone, 770, 32, 900, 300, IMGSource.XPackage2, 0.8);
                }
            }
        }
        public Task CheckWhileBuy(PhoneModel phone)
        {
            if (tempcount < 50)
            {
                return Task.CompletedTask;
            }
            else
            {
                phone.timerSet.timerBuy.Stop();               
            }
            return Task.CompletedTask;
        }

        int countTS = 0;
        public async Task TS(PhoneModel phone)
        {
            if (NormalSearch(phone.hWnd, 70, 155, 140, 200, IMGSource.FoundCheck, 0.96) == true)
            {
                countTS++;
                if (countTS > 1)
                {
                    countTS = 0;
                    phone.clickcountmax = 7;
                    phone.y = 240;
                    phone.timerSet.timerSnipArmor.Start();
                    phone.timerSet.timerTS.Stop();
                }
                return;
            }
            await NormalSearchAndClick(phone, 900, 85, 950, 155, 960, 60, IMGSource.InGame, 0.95, 250);
            await NormalSearchAndClick(phone, 10, 75, 40, 105, 960, 60, IMGSource.InGameNLX, 0.9, 250);
            await NormalSearchAndClick(phone, 660, 100, 730, 175, 780, 160, IMGSource.PtInvitation, 0.95, 250);
            await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd, 0.95, 250);
            await NormalSearchAndClick(phone, 320, 80, 385, 135, 685, 105, IMGSource.PetEnd2, 0.95, 250);
            if (await NormalSearchAndClick(phone, 710, 360, 755, 400, 730, 375, IMGSource.TSS, 0.95, 250)) return;
            if (await NormalSearchAndClick(phone, 825, 505, 855, 550, 730, 375, IMGSource.Setting, 0.95, 250)) return;
            await NormalSearchAndClick(phone, 65, 155, 140, 200, 105, 175, IMGSource.Off, 0.95, 250);

            if (await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XThin, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XMedium, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XBig, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 960, 250, IMGSource.XLarge, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XIcon11, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XPackage1, 0.8)) return;
            if (await SearchReturnAndClick(phone, 770, 32, 900, 250, IMGSource.XPackage2, 0.8)) return;
        }

        int countReadySnip = 0;
        public async Task SnipArmor(PhoneModel phone)           
        {
            await NormalSearchAndClick(phone, 865, 160, 955, 200, 850, 165, IMGSource.Display, 0.95, 250);
            if (phone.Type == "SNIP")
            {
                phone.action.Click(phone.hWnd, 70, 300);
                await NormalSearchAndClick(phone, 195, 525, 240, 550, 70, 300, IMGSource.NotArmor, 0.95, 250);
            }else
            {
                phone.action.Click(phone.hWnd, 70, Setting.YSnipType);
            }
            if (NormalSearch(phone.hWnd, 640, 340, 665, 360, IMGSource.Found, 0.95) == true)
            {
                countReadySnip++;
                if (countReadySnip > 1)
                {
                    countReadySnip = 0;
                    phone.action.Snip(phone);
                    phone.timerSet.timerSnipArmor.Stop();
                }
            }
        }
        public Task ClickXTrade(PhoneModel phone)
        {
            if ((NormalSearch(phone.hWnd, 640, 340, 665, 360, IMGSource.Found, 0.95) == true)
                || (NormalSearch(phone.hWnd, 70, 155, 140, 200, IMGSource.FoundCheck, 0.96) == true))
            {
                phone.timerSet.timerBuy.Stop();
                phone.timerSet.timerRefresh.Stop();
                phone.action.Click(phone.hWnd, 935, 65);
                return Task.CompletedTask;
            }
            return Task.CompletedTask;
        }
        public async Task Violeta(PhoneModel phone)
        {
            phone.violeta++;
            if ((NormalSearch(phone.hWnd, 560, 370, 580, 400, IMGSource.Violet1, 0.93) == true)
                || (NormalSearch(phone.hWnd, 380, 88, 440, 111, IMGSource.Violet2, 0.93) == true))
            {
                phone.timerSet.TimerStopAll();
                phone.Action = "WARNING";
                phone.timerSet.timerVioletaSound.Start();
            }
            if(phone.violeta >= phone.violetamax)
            {
                phone.xpoint8 = SearchReturn(phone.hWnd, 360, 4, 700, 32, IMGSource.MapleIconBar, 0.85);
                if (phone.xpoint8.X != -1)
                {
                    phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                    await Delay(phone, 500);
                    phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                    phone.xpoint8 = new System.Drawing.Point(-1, -1);
                }
                phone.violeta = 0;
            }
        }
        public async Task VioletaSound(PhoneModel phone)
        {
            phone.soundP.Play();
            phone.violetaSound++;
            if (Setting.QuitGameVioleta == 0)
            {
                return;
            }
            else
            {
                if (phone.violetaSound > 9)
                {
                    phone.xpoint8 = SearchReturn(phone.hWnd, 380, 4, 700, 32, IMGSource.MapleIconBar, 0.85);
                    if (phone.xpoint8.X != -1)
                    {
                        phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                        await Delay(phone, 500);
                        phone.action.Click(phone.hWnd, phone.xpoint8.X + 70, phone.xpoint8.Y);
                        phone.xpoint8 = new System.Drawing.Point(-1, -1);
                    }
                }
            }
        }

        //////// DLL _ PrintWindow _ GetWindowRect _ Crop _ CropImage

        #region DLL _ PrintWindow _ GetWindowRect _ Crop _ CropImage

        const uint PW_RENDERFULLCONTENT = 0x00000002;
        const uint PW_CLIENTONLY = 0x00000001;

        [StructLayout(LayoutKind.Sequential)]
        private struct CaptureRect { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct CapturePoint { public int X, Y; }

        [DllImport("User32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool PrintWindow(IntPtr hwnd, IntPtr hDC, uint nFlags);

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr handle, ref Rectangle rect);

        [DllImport("user32.dll", EntryPoint = "GetWindowRect")]
        private static extern bool GetWindowRectNative(IntPtr handle, out CaptureRect rect);

        [DllImport("user32.dll", EntryPoint = "GetClientRect")]
        private static extern bool GetClientRectNative(IntPtr handle, out CaptureRect rect);

        [DllImport("user32.dll", EntryPoint = "ClientToScreen")]
        private static extern bool ClientToScreenNative(IntPtr handle, ref CapturePoint point);

        static Bitmap CropImage(Bitmap source, Rectangle section)
        {
            var bitmap = new Bitmap(section.Width, section.Height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.DrawImage(source, 0, 0, section, GraphicsUnit.Pixel);
                return bitmap;
            }
        }

        public void Crop(IntPtr hWnd)
        {
            System.Drawing.Rectangle rect = new System.Drawing.Rectangle();
            GetWindowRect(hWnd, ref rect);
            ClearCaptureBuffers();
            captureGraphics?.Dispose();
            captureGraphics = null;
            bitmapp?.Dispose();
            bitmapp = new Bitmap(rect.Width - rect.X, rect.Height - rect.Y);
            captureGraphics = Graphics.FromImage(bitmapp);
        }

        public void Dispose()
        {
            ClearCaptureBuffers();
            captureGraphics?.Dispose();
            captureGraphics = null;
            bitmapp?.Dispose();
            bitmapp = null;
        }

        private void ClearCaptureBuffers()
        {
            foreach (var buffer in cropBuffers.Values) buffer.Dispose();
            cropBuffers.Clear(); cropBufferLru.Clear();
        }

        private bool CaptureWindow(IntPtr handle)
        {
            if (bitmapp == null) return false;
            if (captureGraphics == null) captureGraphics = Graphics.FromImage(bitmapp);
            IntPtr hdc = captureGraphics.GetHdc();
            try { return PrintWindow(handle, hdc, PW_RENDERFULLCONTENT); }
            finally { captureGraphics.ReleaseHdc(hdc); }
        }

        private static bool TryGetClientFrameOffset(IntPtr handle, out int offsetX, out int offsetY)
        {
            offsetX = offsetY = 0;
            CaptureRect windowRect, clientRect;
            var clientOrigin = new CapturePoint();
            if (!GetWindowRectNative(handle, out windowRect) ||
                !GetClientRectNative(handle, out clientRect) ||
                clientRect.Right <= 0 || clientRect.Bottom <= 0 ||
                !ClientToScreenNative(handle, ref clientOrigin)) return false;
            offsetX = clientOrigin.X - windowRect.Left;
            offsetY = clientOrigin.Y - windowRect.Top;
            return offsetX >= 0 && offsetY >= 0 &&
                offsetX + clientRect.Right <= windowRect.Right - windowRect.Left &&
                offsetY + clientRect.Bottom <= windowRect.Bottom - windowRect.Top;
        }

        private bool IsValidRegion(Rectangle rect, Image<Bgr, byte> template)
        {
            return bitmapp != null && rect.X >= 0 && rect.Y >= 0 && rect.Width > 0 && rect.Height > 0 &&
                rect.Right <= bitmapp.Width && rect.Bottom <= bitmapp.Height && template != null &&
                template.Width <= rect.Width && template.Height <= rect.Height;
        }

        private Bitmap CopyRegionToBuffer(Rectangle rect)
        {
            var size = new Size(rect.Width, rect.Height);
            CropBuffer buffer;
            if (!cropBuffers.TryGetValue(size, out buffer))
            {
                if (cropBuffers.Count >= CropBufferLimit)
                {
                    var oldest = cropBufferLru.First.Value;
                    cropBufferLru.RemoveFirst();
                    cropBuffers[oldest].Dispose(); cropBuffers.Remove(oldest);
                }
                buffer = new CropBuffer(size);
                cropBuffers.Add(size, buffer);
            }
            var node = cropBufferLru.Find(size);
            if (node != null) cropBufferLru.Remove(node);
            cropBufferLru.AddLast(size);
            buffer.Graphics.DrawImage(bitmapp, new Rectangle(0, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
            return buffer.Bitmap;
        }
        #endregion

        //////// Normal Search

        #region Normal Search

        //public static bool NormalSearch(IntPtr handle, Bitmap bitmapp, int x, int y, int xx, int yy, Image<Bgr, byte> image, double accuracy = 0.96)
        //{

        //    using (Graphics g = Graphics.FromImage(bitmapp))
        //    {
        //        IntPtr hdc = g.GetHdc();
        //        PrintWindow(handle, hdc, 0x00000002);
        //        g.ReleaseHdc(hdc);
        //    }
        //    bitmapp = CropImage(bitmapp, new Rectangle(new Point(x, y), new Size(xx - x, yy - y)));
        //    Image<Bgr, byte> source = new Image<Bgr, byte>(bitmapp);
        //    //bitmapp.Save("test.png");
        //    bitmapp.Dispose();

        //    using (Image<Bgr, byte> result = source.MatchTemplate(image, Emgu.CV.CvEnum.TemplateMatchingType.CcoeffNormed))
        //    {
        //        double[] minValues, maxValues;
        //        Point[] minLocations, maxLocations;
        //        result.MinMax(out minValues, out maxValues, out minLocations, out maxLocations);

        //        if (maxValues[0] > accuracy)
        //        {
        //            result.Dispose();
        //            return true;
        //        }
        //        else
        //        {
        //            result.Dispose();
        //            return false;
        //        }
        //    }
        //}


        public bool NormalSearch(IntPtr handle, int x, int y, int xx, int yy, Image<Bgr, byte> image, double accuracy)
        {
            return FindTemplate(handle, x, y, xx, yy, image, accuracy).X >= 0;
        }


        //public static Point SearchReturn(IntPtr handle, int x, int y, int xx, int yy, string imgTargetPath, double accuracy = 0.96)
        //{
        //    System.Drawing.Rectangle rect = new System.Drawing.Rectangle();
        //    GetWindowRect(handle, ref rect);

        //    Bitmap bitmap = new Bitmap(rect.Width - rect.X, rect.Height - rect.Y);

        //    using (Graphics g = Graphics.FromImage(bitmap))
        //    {
        //        IntPtr hdc = g.GetHdc();
        //        PrintWindow(handle, hdc, 0);
        //        g.ReleaseHdc(hdc);
        //    }

        //    yy = yy + Setting.SizeHeightFix;
        //    y = y + Setting.SizeHeightFix;

        //    bitmap = CropImage(bitmap, new Rectangle(new Point(x, y), new Size(xx - x, yy - y)));

        //    Image<Bgr, byte> source = new Image<Bgr, byte>(bitmap);
        //    Image<Bgr, byte> template = new Image<Bgr, byte>(imgTargetPath);

        //    //bitmap.Save("test.png");
        //    bitmap.Dispose();

        //    using (Image<Bgr, byte> result = source.MatchTemplate(template, Emgu.CV.CvEnum.TemplateMatchingType.CcoeffNormed))
        //    {
        //        double[] minValues, maxValues;
        //        Point[] minLocations, maxLocations;
        //        result.MinMax(out minValues, out maxValues, out minLocations, out maxLocations);

        //        if (maxValues[0] > accuracy)
        //        {
        //            Point temp = new Point(maxLocations[0].X + (template.Size.Width / 2) + x, maxLocations[0].Y + (template.Size.Height / 2) + y); //lấy ra toạ độ giữa ảnh
        //            template.Dispose();
        //            return temp;

        //        }
        //        else
        //        {
        //            template.Dispose();
        //            return new Point(-1, -1);
        //        }
        //    }
        //}

        public Point SearchReturn(IntPtr handle, int x, int y, int xx, int yy, Image<Bgr, byte> image, double accuracy)
        {
            return FindTemplate(handle, x, y, xx, yy, image, accuracy);
        }

        private Point FindTemplate(IntPtr handle, int x, int y, int xx, int yy, Image<Bgr, byte> image, double accuracy)
        {
            Rectangle rect = new Rectangle(x, y, xx - x, yy - y);
            if (!TryGetClientFrameOffset(handle, out var frameX, out var frameY))
            {
                if (RuntimeLogService.IsActive) RuntimeLogService.Error("HWND " + handle.ToInt64().ToString("X"), "Tọa độ khung hình", "Không tính được phần viền để căn vùng dò về client area.");
                return new Point(-1, -1);
            }
            var captureRect = new Rectangle(rect.X + frameX, rect.Y + frameY, rect.Width, rect.Height);
            if (!IsValidRegion(captureRect, image))
            {
                if (RuntimeLogService.IsActive) RuntimeLogService.Error("HWND " + handle.ToInt64().ToString("X"), "Quét ảnh", "Vùng quét không hợp lệ hoặc vượt kích thước khung hình: " + rect);
                if (RuntimeLogService.IsActive) RuntimeLogService.ImageMissed(handle, IMGSource.GetImageName(image), rect);
                return new Point(-1, -1);
            }
            if (!CaptureWindow(handle))
            {
                if (RuntimeLogService.IsActive) RuntimeLogService.Error("HWND " + handle.ToInt64().ToString("X"), "Chụp cửa sổ", "PrintWindow không lấy được khung hình giả lập.");
                if (RuntimeLogService.IsActive) RuntimeLogService.ImageMissed(handle, IMGSource.GetImageName(image), rect);
                return new Point(-1, -1);
            }
            if (!RuntimeLogService.IsActive)
            {
                return MatchRegion(handle, rect, captureRect, image, accuracy, false);
            }
            return MatchRegion(handle, rect, captureRect, image, accuracy, true);
        }

        private Point MatchRegion(IntPtr handle, Rectangle rect, Rectangle captureRect, Image<Bgr, byte> image, double accuracy, bool log)
        {
            Bitmap crop = CopyRegionToBuffer(captureRect);
            using (Image<Bgr, byte> source = new Image<Bgr, byte>(crop))
            {
                using (Image<Gray, float> result = source.MatchTemplate(image, Emgu.CV.CvEnum.TemplateMatchingType.CcoeffNormed))
                {
                    double[] maxValues;
                    Point[] maxLocations;
                    result.MinMax(out _, out maxValues, out _, out maxLocations);
                    var name = IMGSource.GetImageName(image);
                    if (maxValues[0] <= accuracy)
                    {
                        if (log) RuntimeLogService.ImageMissed(handle, name, rect);
                        return new Point(-1, -1);
                    }
                    // Search/click coordinates are both relative to the emulator client area.
                    var point = new Point(maxLocations[0].X + image.Width / 2 + rect.X, maxLocations[0].Y + image.Height / 2 + rect.Y);
                    if (log) RuntimeLogService.ImageFound(handle, name, rect, point, maxValues[0]);
                    return point;
                }
            }
        }

        //////// Mini Search
        #region Mini Search

        static int[][] pos;
        static int regionCount; //số lượng vùng quét

        public static void SetPos()
        {
            string[] regions = System.IO.File.ReadAllLines(@".settings\pos.txt"); //đọc file lấy ra từng dòng (vùng) cho vào mảng regions
            regionCount = regions.Length; //lấy ra số lượng vùng
            pos = new int[regionCount][]; //khai báo số lượng mảng (vùng) cần tạo cho pos

            for (int i = 0; i < regionCount; i++) //chạy từng vùng
            {
                char[] separator = new char[] { '|' };
                string[] xyxxyy = regions[i].Split(separator); //tách lấy ra x,y,xx,yy giữa mỗi "|"

                pos[i] = new int[4];
                for (int j = 0; j < 4; j++) //chạy cho mỗi điểm x y xx yy (=> là 4)
                {
                    pos[i][j] = Convert.ToInt32(xyxxyy[j]); //nạp vào x,y,xx,yy cho mỗi vùng quét
                }
            }
            //pos[0][0] = 0; pos[0][1] = 0; pos[0][2] = 100; pos[0][3] = 100;  //x,y,xx,yy
            //pos[1][0] = 100; pos[1][1] = 0; pos[1][2] = 100; pos[1][3] = 100;
            //pos[2][0] = 200; pos[2][1] = 0; pos[2][2] = 100; pos[2][3] = 100;
            //pos[3][0] = 300; pos[3][1] = 0; pos[3][2] = 100; pos[3][3] = 100;
        }

        public static int SearchME(IntPtr handle, string imgTargetPath, double accuracy = 0.90)
        {
            int region = -1;
            System.Drawing.Rectangle rect = new System.Drawing.Rectangle();
            GetWindowRect(handle, ref rect);

            Bitmap bitmap = new Bitmap(rect.Width - rect.X, rect.Height - rect.Y);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                IntPtr hdc = g.GetHdc();
                PrintWindow(handle, hdc, 0); //in màn hình inactiveWindow vào bitmap
                g.ReleaseHdc(hdc);
            }
            for (int i = 0; i < regionCount; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Bitmap bitmapClone = CropImage(bitmap, new Rectangle(new Point(pos[i][0], pos[i][1]), new Size(pos[i][2], pos[i][3]))); //cắt ra vùng quét nhỏ từ bitmap fullscreen

                    Image<Bgr, byte> source = new Image<Bgr, byte>(bitmapClone);
                    Image<Bgr, byte> template = new Image<Bgr, byte>(imgTargetPath);

                    bitmapClone.Save("test" + i + ".png");

                    using (Image<Gray, float> result = source.MatchTemplate(template, Emgu.CV.CvEnum.TemplateMatchingType.CcoeffNormed))
                    {
                        double[] minValues, maxValues;
                        Point[] minLocations, maxLocations;
                        result.MinMax(out minValues, out maxValues, out minLocations, out maxLocations);

                        if (maxValues[0] > accuracy)
                        {
                            bitmapClone.Dispose();
                            bitmap.Dispose();
                            return region = i; //xuất ra vùng tìm thấy 
                        }
                        bitmapClone.Dispose();
                    }
                }
            }
            bitmap.Dispose();
            return region; //nếu không tìm thấy return -1;
        }

        #endregion
        #endregion
        private bool IsRGBnear(Color color, Color targetColor, int tolerance)
        {
            // Check if the RGB values of color are near the targetColor within the given tolerance
            return Math.Abs(color.R - targetColor.R) <= tolerance &&
                   Math.Abs(color.G - targetColor.G) <= tolerance &&
                   Math.Abs(color.B - targetColor.B) <= tolerance;
        }
        private bool IsRGBexact(Color color, Color targetColor)
        {
            // Check if the RGB values of color are exactly equal to the targetColor
            return color == targetColor;
        }

        public bool ColorisRGBnear(IntPtr handle, int x, int y, Color targetColor, int tolerance)
        {
            Color color = GetColorAt(handle, x, y);
            //bool isNear = IsRGBnear(color, targetColor, tolerance);
            if (color == targetColor)
            {
                return true;
            }
            else return false;
        }
        public bool ColorisRGBexact(IntPtr handle, int x, int y, Color targetColor)
        {
            Color color = GetColorAt(handle, x, y);
            bool isExact = IsRGBexact(color, targetColor);
            return isExact;
        }
        public Color GetColorAt(IntPtr handle, int x, int y)
        {
            Rectangle rect = new Rectangle(x, y, 1, 1);
            using (Graphics g = Graphics.FromImage(bitmapp))
            {
                IntPtr hdc = g.GetHdc();
                try
                {
                    PrintWindow(handle, hdc, PW_RENDERFULLCONTENT);
                }
                finally
                {
                    g.ReleaseHdc(hdc);
                }
            }

            using (Bitmap croppedBitmap = new Bitmap(rect.Width, rect.Height))
            {
                using (Graphics g = Graphics.FromImage(croppedBitmap))
                {
                    g.DrawImage(bitmapp, new Rectangle(0, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
                }

                Color color = croppedBitmap.GetPixel(0, 0);
                return color;
            }
        }


    }
}
