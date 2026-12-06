using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

namespace SnipBasic
{
    internal sealed class ToolSettingsWindow : Window
    {
        private const int HotkeyId = 0x4D45;
        private const int WmHotkey = 0x0312;
        private const uint ModControl = 0x0002, ModShift = 0x0004, VkF8 = 0x77;
        private readonly ObservableCollection<EmulatorTargetSetting> targets;
        private readonly DataGrid targetGrid;
        private readonly ComboBox processPicker;
        private readonly TextBox xBox, yBox;
        private readonly TextBlock status, processDetails;
        private HwndSource source;
        private bool hotkeyRegistered;

        public ToolSettingsWindow()
        {
            Title = "Settings"; Width = 1220; Height = 720; MinWidth = 1050; MinHeight = 600;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#F3F5F8");
            targets = new ObservableCollection<EmulatorTargetSetting>(ToolSettingsStore.Load().Targets.Select(item => item.Clone()));

            var root = new Grid { Margin = new Thickness(22) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.45, GridUnitType.Star) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Content = root;

            var header = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
            header.Children.Add(new TextBlock { Text = "Settings", FontSize = 25, FontWeight = FontWeights.SemiBold, Foreground = Brush("#202938") });
            header.Children.Add(new TextBlock { Text = "Quản lý giả lập và thử click nền trong cùng một cửa sổ.", FontSize = 13, Foreground = Brush("#667085"), Margin = new Thickness(0, 4, 0, 0) });
            Grid.SetRow(header, 0); Grid.SetColumnSpan(header, 2); root.Children.Add(header);

            var targetsCard = Card(); Grid.SetRow(targetsCard, 1); Grid.SetColumn(targetsCard, 0); root.Children.Add(targetsCard);
            var targetsPanel = new DockPanel { Margin = new Thickness(16) }; targetsCard.Child = targetsPanel;
            var targetHead = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            var targetTitle = new StackPanel();
            targetTitle.Children.Add(new TextBlock { Text = "Emulator targets", FontSize = 17, FontWeight = FontWeights.SemiBold, Foreground = Brush("#202938") });
            targetTitle.Children.Add(new TextBlock { Text = "Các process được nhận diện tự động bởi ứng dụng.", FontSize = 12, Foreground = Brush("#667085"), Margin = new Thickness(0, 3, 0, 0) });
            targetHead.Children.Add(targetTitle);
            var targetButtons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var addBlank = Button("New", "#EAF0FF", "#254E9B"); addBlank.Click += AddBlank_Click;
            var remove = Button("Remove", "#F2F4F7", "#475467"); remove.Margin = new Thickness(6, 0, 0, 0); remove.Click += Remove_Click;
            targetButtons.Children.Add(addBlank); targetButtons.Children.Add(remove);
            DockPanel.SetDock(targetButtons, Dock.Right); targetHead.Children.Add(targetButtons);
            DockPanel.SetDock(targetHead, Dock.Top); targetsPanel.Children.Add(targetHead);

            targetGrid = new DataGrid
            {
                ItemsSource = targets, AutoGenerateColumns = false, CanUserAddRows = true, CanUserDeleteRows = true,
                IsReadOnly = false, HeadersVisibility = DataGridHeadersVisibility.Column,
                GridLinesVisibility = DataGridGridLinesVisibility.Horizontal, RowHeight = 34,
                AlternatingRowBackground = Brush("#FAFBFC"), Background = Brushes.White,
                BorderBrush = Brush("#E4E7EC"), BorderThickness = new Thickness(1)
            };
            targetGrid.Columns.Add(TextColumn("ID", "Id", 78));
            targetGrid.Columns.Add(TextColumn("Tên hiển thị", "DisplayName", 110));
            targetGrid.Columns.Add(TextColumn("Process", "ProcessName", 115));
            targetGrid.Columns.Add(TextColumn("Đường dẫn EXE", "ExecutablePath", 220));
            targetGrid.Columns.Add(TextColumn("Tiêu đề chứa", "TitleContains", 120));
            targetsPanel.Children.Add(targetGrid);

            var testCard = Card(); testCard.Margin = new Thickness(14, 0, 0, 0); Grid.SetRow(testCard, 1); Grid.SetColumn(testCard, 1); root.Children.Add(testCard);
            var testPanel = new StackPanel { Margin = new Thickness(18) }; testCard.Child = testPanel;
            testPanel.Children.Add(new TextBlock { Text = "Test click", FontSize = 17, FontWeight = FontWeights.SemiBold, Foreground = Brush("#202938") });
            testPanel.Children.Add(new TextBlock { Text = "Chọn cửa sổ/process đang chạy để gửi click thử.", FontSize = 12, Foreground = Brush("#667085"), Margin = new Thickness(0, 3, 0, 13) });

            var selectLabel = Label("Cửa sổ / process đang chạy"); testPanel.Children.Add(selectLabel);
            var pickRow = new DockPanel { Margin = new Thickness(0, 4, 0, 8) };
            var refresh = Button("Làm mới", "#F2F4F7", "#344054"); refresh.Margin = new Thickness(8, 0, 0, 0); refresh.Click += (s, e) => RefreshWindows();
            DockPanel.SetDock(refresh, Dock.Right); pickRow.Children.Add(refresh);
            processPicker = new ComboBox { MinHeight = 34, DisplayMemberPath = "DisplayText", Padding = new Thickness(7, 5, 7, 5), VerticalContentAlignment = VerticalAlignment.Center };
            processPicker.SelectionChanged += ProcessPicker_SelectionChanged; pickRow.Children.Add(processPicker); testPanel.Children.Add(pickRow);

            processDetails = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush("#475467"), Background = Brush("#F8FAFC"), Padding = new Thickness(10), MinHeight = 68 };
            testPanel.Children.Add(processDetails);
            var addFromProcess = Button("＋  Thêm process đã chọn vào targets", "#EAF0FF", "#254E9B"); addFromProcess.HorizontalContentAlignment = HorizontalAlignment.Center; addFromProcess.Margin = new Thickness(0, 10, 0, 16); addFromProcess.Click += AddSelectedProcess_Click;
            testPanel.Children.Add(addFromProcess);

            testPanel.Children.Add(Label("Tọa độ client của cửa sổ"));
            var coords = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 8) };
            coords.Children.Add(new TextBlock { Text = "X", VerticalAlignment = VerticalAlignment.Center, Foreground = Brush("#475467") });
            xBox = CoordinateBox("400"); coords.Children.Add(xBox);
            coords.Children.Add(new TextBlock { Text = "Y", VerticalAlignment = VerticalAlignment.Center, Foreground = Brush("#475467") });
            yBox = CoordinateBox("300"); coords.Children.Add(yBox);
            testPanel.Children.Add(coords);
            var capture = Button("Lấy tọa độ · Ctrl + Shift + F8", "#F2F4F7", "#344054"); capture.HorizontalContentAlignment = HorizontalAlignment.Center; capture.Click += (s, e) => CaptureCursor(); testPanel.Children.Add(capture);
            var click = Button("Test click", "#2563EB", "#FFFFFF"); click.FontWeight = FontWeights.SemiBold; click.HorizontalContentAlignment = HorizontalAlignment.Center; click.Margin = new Thickness(0, 8, 0, 0); click.Click += TestClick_Click; testPanel.Children.Add(click);

            status = new TextBlock { Text = "Rê chuột lên điểm cần test trong giả lập rồi nhấn Ctrl+Shift+F8. Tool chỉ đọc tọa độ; click thử dùng PostMessage và không di chuyển chuột.", TextWrapping = TextWrapping.Wrap, Foreground = Brush("#475467"), Margin = new Thickness(0, 14, 0, 0) };
            testPanel.Children.Add(status);

            var footer = new DockPanel { Margin = new Thickness(0, 16, 0, 0) };
            var defaults = Button("Khôi phục mặc định", "#F2F4F7", "#475467"); defaults.Click += Defaults_Click;
            DockPanel.SetDock(defaults, Dock.Left); footer.Children.Add(defaults);
            var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var cancel = Button("Hủy", "#FFFFFF", "#344054"); cancel.Click += (s, e) => { DialogResult = false; };
            var save = Button("Lưu thay đổi", "#2563EB", "#FFFFFF"); save.FontWeight = FontWeights.SemiBold; save.Margin = new Thickness(8, 0, 0, 0); save.Click += Save_Click;
            actions.Children.Add(cancel); actions.Children.Add(save); DockPanel.SetDock(actions, Dock.Right); footer.Children.Add(actions);
            Grid.SetRow(footer, 2); Grid.SetColumnSpan(footer, 2); root.Children.Add(footer);

            Loaded += (s, e) => RefreshWindows();
            SourceInitialized += OnSourceInitialized;
            Closed += OnClosed;
        }

        private static System.Windows.Media.Brush Brush(string color) { return (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(color); }
        private static Border Card() { return new Border { Background = Brushes.White, BorderBrush = Brush("#E4E7EC"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(0) }; }
        private static Button Button(string text, string background, string foreground) { return new Button { Content = text, Background = Brush(background), Foreground = Brush(foreground), BorderBrush = Brush("#D0D5DD"), BorderThickness = new Thickness(1), Padding = new Thickness(10, 6, 10, 6), MinHeight = 32, Cursor = System.Windows.Input.Cursors.Hand }; }
        private static TextBlock Label(string text) { return new TextBlock { Text = text, FontWeight = FontWeights.Medium, Foreground = Brush("#344054") }; }
        private static TextBox CoordinateBox(string text) { return new TextBox { Text = text, Width = 78, Height = 32, Margin = new Thickness(6, 0, 15, 0), VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(6, 3, 6, 3) }; }
        private static DataGridTextColumn TextColumn(string header, string property, double width) { return new DataGridTextColumn { Header = header, Binding = new System.Windows.Data.Binding(property) { UpdateSourceTrigger = System.Windows.Data.UpdateSourceTrigger.LostFocus }, Width = width }; }

        private void AddBlank_Click(object sender, RoutedEventArgs e)
        {
            var item = new EmulatorTargetSetting { Id = UniqueId("emulator"), DisplayName = "New emulator", ProcessName = "", ExecutablePath = "", TitleContains = "" };
            targets.Add(item); targetGrid.SelectedItem = item; targetGrid.ScrollIntoView(item); targetGrid.BeginEdit();
        }
        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var selected = targetGrid.SelectedItem as EmulatorTargetSetting;
            if (selected != null) targets.Remove(selected);
        }
        private void Defaults_Click(object sender, RoutedEventArgs e)
        {
            targets.Clear(); foreach (var item in ToolSettings.Defaults().Targets) targets.Add(item);
        }
        private string UniqueId(string seed)
        {
            var clean = new string((seed ?? "emulator").ToLowerInvariant().Where(ch => Char.IsLetterOrDigit(ch) || ch == '-').ToArray());
            if (clean.Length == 0) clean = "emulator";
            var candidate = clean; var suffix = 2;
            while (targets.Any(t => String.Equals(t.Id, candidate, StringComparison.OrdinalIgnoreCase))) candidate = clean + "-" + suffix++;
            return candidate;
        }

        private void RefreshWindows()
        {
            var previous = processPicker.SelectedItem as EmulatorWindowInfo;
            var items = EmulatorInputService.FindVisibleWindows(); processPicker.ItemsSource = items;
            if (previous != null) foreach (var item in items) if (item.Handle == previous.Handle) { processPicker.SelectedItem = item; break; }
            if (processPicker.SelectedItem == null && items.Count > 0) processPicker.SelectedIndex = 0;
            if (items.Count == 0) { processDetails.Text = "Không tìm thấy cửa sổ hiển thị. Hãy mở giả lập rồi bấm Làm mới."; status.Text = "Không có cửa sổ để test."; }
            else status.Text = "Tìm thấy " + items.Count + " cửa sổ hiển thị. Cửa sổ chưa cấu hình vẫn có thể test và thêm vào targets.";
        }

        private void ProcessPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = processPicker.SelectedItem as EmulatorWindowInfo;
            processDetails.Text = selected == null ? "Chưa chọn process." :
                "Process: " + selected.ProcessName + " (PID " + selected.ProcessId + ")\nEXE: " + selected.ExecutablePath + "\nTitle: " + (String.IsNullOrWhiteSpace(selected.Title) ? "(trống)" : selected.Title) + "\nHWND: 0x" + selected.Handle.ToInt64().ToString("X") + (selected.Target == null ? "\nTarget: chưa cấu hình" : "\nTarget: " + selected.Target.DisplayName);
        }

        private void AddSelectedProcess_Click(object sender, RoutedEventArgs e)
        {
            var selected = processPicker.SelectedItem as EmulatorWindowInfo;
            if (selected == null) { status.Text = "Chọn process trong danh sách trước."; return; }
            var duplicate = targets.FirstOrDefault(t => String.Equals(t.ProcessName, selected.ProcessName, StringComparison.OrdinalIgnoreCase) &&
                (!String.IsNullOrWhiteSpace(selected.ExecutablePath) && String.Equals(t.ExecutablePath, selected.ExecutablePath, StringComparison.OrdinalIgnoreCase)));
            if (duplicate != null)
            {
                targetGrid.SelectedItem = duplicate; targetGrid.ScrollIntoView(duplicate);
                status.Text = "Process này đã có trong targets: " + duplicate.DisplayName + ". Đã chọn dòng tương ứng."; return;
            }
            var display = String.IsNullOrWhiteSpace(selected.ProcessName) ? "Emulator" : selected.ProcessName;
            var item = new EmulatorTargetSetting
            {
                Id = UniqueId(display), DisplayName = display, ProcessName = selected.ProcessName,
                ExecutablePath = selected.ExecutablePath ?? "", TitleContains = selected.Title ?? ""
            };
            targets.Add(item); targetGrid.SelectedItem = item; targetGrid.ScrollIntoView(item);
            status.Text = "Đã thêm " + display + " vào danh sách. Bấm Lưu thay đổi để áp dụng.";
        }

        private void CaptureCursor()
        {
            var selected = processPicker.SelectedItem as EmulatorWindowInfo;
            int screenX, screenY, clientX, clientY;
            if (selected == null) { status.Text = "Chọn cửa sổ/process trước."; return; }
            if (!EmulatorInputService.TryGetCursorPosition(out screenX, out screenY) || !EmulatorInputService.TryScreenToClient(selected.Handle, screenX, screenY, out clientX, out clientY))
            { status.Text = "Không đọc được vị trí chuột hoặc không đổi được tọa độ cửa sổ."; return; }
            xBox.Text = clientX.ToString(); yBox.Text = clientY.ToString();
            status.Text = "Đã lấy tọa độ client X=" + clientX + ", Y=" + clientY + ".";
        }

        private void TestClick_Click(object sender, RoutedEventArgs e)
        {
            var selected = processPicker.SelectedItem as EmulatorWindowInfo; int x, y;
            if (selected == null) { status.Text = "Chọn cửa sổ/process trước."; return; }
            if (!Int32.TryParse(xBox.Text, out x) || !Int32.TryParse(yBox.Text, out y)) { status.Text = "X và Y phải là số nguyên."; return; }
            string result; var ok = EmulatorInputService.TryClick(selected.Handle, x, y, out result);
            status.Text = (ok ? "Đã gửi click nền. " : "Gửi click thất bại. ") + result + " Nếu message đều OK nhưng giả lập không phản hồi, cửa sổ có thể không hỗ trợ PostMessage.";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            targetGrid.CommitEdit(DataGridEditingUnit.Cell, true); targetGrid.CommitEdit(DataGridEditingUnit.Row, true);
            var ids = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var target in targets)
            {
                target.Id = (target.Id ?? "").Trim(); target.DisplayName = (target.DisplayName ?? "").Trim();
                target.ProcessName = (target.ProcessName ?? "").Trim(); target.ExecutablePath = (target.ExecutablePath ?? "").Trim(); target.TitleContains = (target.TitleContains ?? "").Trim();
                if (target.Id.Length == 0 || target.DisplayName.Length == 0 || (String.IsNullOrWhiteSpace(target.ProcessName) && String.IsNullOrWhiteSpace(target.ExecutablePath) && String.IsNullOrWhiteSpace(target.TitleContains)))
                { MessageBox.Show(this, "Mỗi target cần ID, tên hiển thị và ít nhất Process, đường dẫn EXE hoặc tiêu đề.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                if (!ids.Add(target.Id)) { MessageBox.Show(this, "ID bị trùng: " + target.Id, "ID không duy nhất", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            }
            try
            {
                ToolSettingsStore.Save(new ToolSettings { Targets = targets.Select(item => item.Clone()).ToList() });
                EmulatorInputService.ReloadTargets(); DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show(this, "Không lưu được settings: " + ex.Message, "Settings", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            var handle = new WindowInteropHelper(this).Handle; source = HwndSource.FromHwnd(handle);
            if (source != null) source.AddHook(WndProc);
            hotkeyRegistered = RegisterHotKey(handle, HotkeyId, ModControl | ModShift, VkF8);
        }
        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WmHotkey && wParam.ToInt32() == HotkeyId) { CaptureCursor(); handled = true; }
            return IntPtr.Zero;
        }
        private void OnClosed(object sender, EventArgs e)
        {
            var handle = new WindowInteropHelper(this).Handle;
            if (hotkeyRegistered) UnregisterHotKey(handle, HotkeyId);
            if (source != null) source.RemoveHook(WndProc);
        }

        [StructLayout(LayoutKind.Sequential)] private struct NativePoint { public int X; public int Y; }
        [DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hwnd, int id);
    }
}
