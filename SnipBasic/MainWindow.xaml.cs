using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace SnipBasic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        PhoneData pdata = new PhoneData();
        IMGSource imgSource = new IMGSource();
        public static DataGrid MyDataGrid;
        IMGSearch imgSearch = new IMGSearch();
        Action action = new Action();
        Random rd = new Random();
        DispatcherTimer timerProcess = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(Setting.DelayProcess) };
        public MainWindow()
        {
            InitializeComponent();
            this.Top = 250;
            this.Left = 1100;
            MyDataGrid = myDataGrid;
            timerProcess.Tick += TimerProcess_Tick;
            timerProcess.Start();
        }

        private bool isTaskExecuting = false;

        Stopwatch watch = new Stopwatch();

        void TimerProcess_Tick(object sender, EventArgs e)
        {
            if (isTaskExecuting)
            {
                return; // Nếu tác vụ đang được thực thi, không làm gì hết
            }

            isTaskExecuting = true;

            try
            {
                //thêm vào datagird
                pdata.AddPhone(); //thực hiện chạy hàm AddPhone bên phonedata kiểm tra //trong AddPhone này nếu duyệt được sẽ thêm vào phoneList cho nên bước tiếp theo duyệt phoneList

                pdata.RemovePhone(); //hàm này sẽ xóa những item trong phoneList nào không còn tồn tại (đã tắt) trong process[].

                myDataGrid.ItemsSource = PhoneData.phoneList;
            }
            finally //kết thúc "try"
            {
                isTaskExecuting = false;
            }
            if(PhoneData.phoneList.Count >= Setting.PhoneCount)
            {
                timerProcess.Stop();
            }
        }

        ////////// Linh_Tinh //////////////////////////////
        ///////////////////////////////////////////////////
        #region Linh_Tinh
        public struct Input
        {
            public int type;
            public InputUnion u;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MouseInput
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct HardwareInput
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)] public MouseInput mi;
            [FieldOffset(0)] public KeyboardInput ki;
            [FieldOffset(0)] public HardwareInput hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KeyboardInput
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [Flags]
        public enum KeyEventF
        {
            KeyDown = 0x0000,
            ExtendedKey = 0x0001,
            KeyUp = 0x0002,
            Unicode = 0x0004,
            Scancode = 0x0008
        }

        [Flags]
        public enum MouseEventF
        {
            Absolute = 0x8000,
            HWheel = 0x01000,
            Move = 0x0001,
            MoveNoCoalesce = 0x2000,
            LeftDown = 0x0002,
            LeftUp = 0x0004,
            RightDown = 0x0008,
            RightUp = 0x0010,
            MiddleDown = 0x0020,
            MiddleUp = 0x0040,
            VirtualDesk = 0x4000,
            Wheel = 0x0800,
            XDown = 0x0080,
            XUp = 0x0100
        }
        [DllImport("user32.dll")]
        private static extern IntPtr GetMessageExtraInfo();

        private void myDataGrid_SizeChanged(object sender, SizeChangedEventArgs e) //mỗi khi cái datagrid thay đổi size (thêm 1 dòng sẽ thay đổi height) thì: 
        {
            double gridWidth = myDataGrid.ActualWidth; //lấy width của myDataGrid
            double gridHeight = myDataGrid.ActualHeight; //lấy height
            double windowWidth = gridWidth + 40;
            double windowHeight = gridHeight + 60;

            this.Width = windowWidth; //this tức là cái width của form này
            this.Height = windowHeight;

            this.Title = "SnipBasic | ĐANG BẬT: " + PhoneData.phoneList.Count + "   TABS";
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, Input[] pInputs, int cbSize);

        [DllImport("User32.dll")]
        public static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }
        #endregion
        private void btnAction_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

            var phone = ((Label)sender).Tag as PhoneModel;

            if (phone != null)
                if (phone.Action == "START")
                {
                    phone.Action = "STOP";
                    phone.imgSearch.SetAllCountZero(phone);
                    phone.imgSearch.Crop(phone.hWnd);
                    if(Setting.OneHour == 1)
                    {
                        phone.violetamax = rd.Next(720, 720);
                    }else
                    {
                        phone.violetamax = rd.Next(5560, 5960);
                    }
                    //phone.timerSet.timerTest.Start();
                    phone.timerSet.timerGeneralCheck.Start();
                    //phone.action.Click(phone.hWnd, 110, 333);
                }
                else if (phone.Action == "STOP")
                {
                    phone.Action = "START";
                    phone.timerSet.TimerStopAll();
                }
                else if (phone.Action == "WARNING")
                {
                    phone.Action = "START";
                    phone.timerSet.TimerStopAll();
                }
        }

        private bool isSorted = false;
        private void myDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            DataGridColumn column = myDataGrid.Columns[0]; //columns 0 là cột đầu
            if (myDataGrid != null)
            {
                if (!isSorted)
                {
                    isSorted = true;
                    // Sắp xếp theo cột và kiểu tăng dần
                    myDataGrid.Items.SortDescriptions.Clear();
                    myDataGrid.Items.SortDescriptions.Add(new SortDescription(column.SortMemberPath, ListSortDirection.Descending));
                    column.SortDirection = ListSortDirection.Descending;
                }
                else
                {
                    //hủy sort
                    isSorted = false;
                    myDataGrid.Items.SortDescriptions.Clear();
                    column.SortDirection = null;
                    e.Handled = true;
                }
                myDataGrid.Items.Refresh();
            }
        }
        private void Combobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            var phone = cb.DataContext as PhoneModel;
            if (phone != null)
            {
                phone.Type = cb.SelectedValue.ToString();
            }
        }
    }
}
