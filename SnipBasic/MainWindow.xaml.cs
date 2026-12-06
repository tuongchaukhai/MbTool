using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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
        private RuntimeLogWindow runtimeLogWindow;
        private readonly DispatcherTimer saveWindowSizeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
        public static DataGrid MyDataGrid;
        Random rd = new Random();
        DispatcherTimer timerProcess = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(Setting.DelayProcess) };
        public MainWindow()
        {
            InitializeComponent();
            double savedWidth, savedHeight;
            if (WindowSizeStore.TryLoad(out savedWidth, out savedHeight))
            {
                Width = Math.Max(MinWidth, Math.Min(savedWidth, SystemParameters.WorkArea.Width));
                Height = Math.Max(MinHeight, Math.Min(savedHeight, SystemParameters.WorkArea.Height));
            }
            saveWindowSizeTimer.Tick += SaveWindowSizeTimer_Tick;
            SizeChanged += MainWindow_SizeChanged;
            MyDataGrid = myDataGrid;
            myDataGrid.ItemsSource = PhoneData.phoneList;
            PhoneData.phoneList.CollectionChanged += PhoneList_CollectionChanged;
            UpdateUiSummary();
            timerProcess.Tick += TimerProcess_Tick;
            timerProcess.Start();
            Closed += MainWindow_Closed;
        }

        private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (WindowState != WindowState.Normal) return;
            saveWindowSizeTimer.Stop();
            saveWindowSizeTimer.Start();
        }

        private void SaveWindowSizeTimer_Tick(object sender, EventArgs e)
        {
            saveWindowSizeTimer.Stop();
            SaveWindowSize();
        }

        private void SaveWindowSize()
        {
            if (WindowState == WindowState.Normal) WindowSizeStore.Save(ActualWidth, ActualHeight);
        }

        private async void ToolSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new ToolSettingsWindow { Owner = this };
            if (settingsWindow.ShowDialog() == true)
            {
                await RefreshPhonesAsync();
            }
        }

        private void LiveLog_Click(object sender, RoutedEventArgs e)
        {
            if (runtimeLogWindow != null) { runtimeLogWindow.Activate(); return; }
            runtimeLogWindow = new RuntimeLogWindow { Owner = this };
            runtimeLogWindow.Closed += (s, args) => runtimeLogWindow = null;
            runtimeLogWindow.Show();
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
            saveWindowSizeTimer.Stop();
            SaveWindowSize();
            timerProcess.Stop();
            if (runtimeLogWindow != null) runtimeLogWindow.Close();
            PhoneData.phoneList.CollectionChanged -= PhoneList_CollectionChanged;
            foreach (var phone in PhoneData.phoneList.ToArray())
            {
                PhoneData.phoneList.Remove(phone);
                phone.Dispose();
            }
        }

        private void PhoneList_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateUiSummary();
        }

        private void UpdateUiSummary()
        {
            var count = PhoneData.phoneList.Count;
            phoneCountText.Text = count == 1 ? "1 giả lập" : count + " giả lập";
            emptyState.Visibility = count == 0 ? Visibility.Visible : Visibility.Collapsed;
            Title = count == 0 ? "SnipBasic" : "SnipBasic · " + count + " giả lập";
        }

        private void btnAction_Click(object sender, RoutedEventArgs e)
        {
            var phone = ((Button)sender).Tag as PhoneModel;
            if (phone == null) return;

            if (phone.Action == "START")
            {
                RuntimeLogService.State(phone.DisplayName, "Đã bắt đầu quét và chạy tác vụ.");
                phone.Action = "STOP";
                phone.imgSearch.SetAllCountZero(phone);
                phone.imgSearch.Crop(phone.hWnd);
                phone.violetamax = Setting.OneHour == 1 ? rd.Next(720, 720) : rd.Next(5560, 5960);
                phone.timerSet.timerGeneralCheck.Start();
            }
            else if (phone.Action == "STOP" || phone.Action == "WARNING")
            {
                RuntimeLogService.State(phone.DisplayName, "Đã dừng tác vụ.");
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
            var selectedType = cb.SelectedValue as string;
            if (phone != null && !String.IsNullOrWhiteSpace(selectedType)) phone.Type = selectedType;
        }
    }
}
