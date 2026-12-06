using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;

namespace SnipBasic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        PhoneData pdata = new PhoneData();
        public static DataGrid MyDataGrid;
        Random rd = new Random();
        DispatcherTimer timerProcess = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(Setting.DelayProcess) };
        public MainWindow()
        {
            InitializeComponent();
            this.Top = 250;
            this.Left = 1100;
            MyDataGrid = myDataGrid;
            myDataGrid.ItemsSource = PhoneData.phoneList;
            timerProcess.Tick += TimerProcess_Tick;
            timerProcess.Start();
            Closed += MainWindow_Closed;
        }

        private async void ToolSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new ToolSettingsWindow { Owner = this };
            if (settingsWindow.ShowDialog() == true)
            {
                await RefreshPhonesAsync();
            }
        }

        private bool isTaskExecuting = false;

        async void TimerProcess_Tick(object sender, EventArgs e)
        {
            if (isTaskExecuting)
            {
                return; // Nếu tác vụ đang được thực thi, không làm gì hết
            }

            isTaskExecuting = true;

            try
            {
                await RefreshPhonesAsync();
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

        private async Task RefreshPhonesAsync()
        {
            try
            {
                var windows = await Task.Run(() => EmulatorInputService.FindEmulatorWindows());
                pdata.RefreshPhones(windows);
                if (PhoneData.phoneList.Count >= Setting.PhoneCount) timerProcess.Stop();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Emulator discovery failed: {0}", ex);
            }
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            timerProcess.Stop();
            foreach (var phone in PhoneData.phoneList.ToArray())
            {
                PhoneData.phoneList.Remove(phone);
                phone.Dispose();
            }
        }

        private void myDataGrid_SizeChanged(object sender, SizeChangedEventArgs e) //mỗi khi cái datagrid thay đổi size (thêm 1 dòng sẽ thay đổi height) thì: 
        {
            double gridWidth = myDataGrid.ActualWidth; //lấy width của myDataGrid
            double gridHeight = myDataGrid.ActualHeight; //lấy height
            double windowWidth = gridWidth + 40;
            double windowHeight = gridHeight + 95;

            this.Width = windowWidth; //this tức là cái width của form này
            this.Height = windowHeight;

            this.Title = "SnipBasic | ĐANG BẬT: " + PhoneData.phoneList.Count + "   TABS";
        }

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
