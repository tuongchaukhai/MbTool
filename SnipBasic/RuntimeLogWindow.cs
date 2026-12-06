using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SnipBasic
{
    internal sealed class RuntimeLogWindow : Window
    {
        private const int MaxEntries = 400;
        private readonly ObservableCollection<RuntimeLogEntry> entries = new ObservableCollection<RuntimeLogEntry>();
        private readonly DataGrid grid;
        private bool isClosed;

        public RuntimeLogWindow()
        {
            Title = "Live log · SnipBasic"; Width = 760; Height = 430; MinWidth = 560; MinHeight = 280;
            WindowStartupLocation = WindowStartupLocation.CenterOwner; Background = System.Windows.Media.Brushes.White;
            var root = new DockPanel { Margin = new Thickness(10) };
            var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 0, 8) };
            var clear = new Button { Content = "Xóa", MinWidth = 70, Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(10, 5, 10, 5) };
            clear.Click += (s, e) => entries.Clear();
            var export = new Button { Content = "Xuất log…", MinWidth = 90, Padding = new Thickness(10, 5, 10, 5) };
            export.Click += Export_Click;
            bar.Children.Add(clear); bar.Children.Add(export); DockPanel.SetDock(bar, Dock.Top); root.Children.Add(bar);
            grid = new DataGrid { ItemsSource = entries, IsReadOnly = true, AutoGenerateColumns = false, CanUserAddRows = false,
                HeadersVisibility = DataGridHeadersVisibility.Column, GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                RowHeaderWidth = 0, EnableRowVirtualization = true, EnableColumnVirtualization = true };
            grid.Columns.Add(new DataGridTextColumn { Header = "THỜI GIAN", Binding = new System.Windows.Data.Binding("Time") { StringFormat = "HH:mm:ss.fff" }, Width = 100 });
            grid.Columns.Add(new DataGridTextColumn { Header = "GIẢ LẬP", Binding = new System.Windows.Data.Binding("Target"), Width = 135 });
            grid.Columns.Add(new DataGridTextColumn { Header = "SỰ KIỆN", Binding = new System.Windows.Data.Binding("Type"), Width = 120 });
            grid.Columns.Add(new DataGridTextColumn { Header = "CHI TIẾT", Binding = new System.Windows.Data.Binding("Message"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            root.Children.Add(grid); Content = root;
            RuntimeLogService.Attach(Receive);
            Closed += OnClosed;
        }

        private void Receive(RuntimeLogEntry entry)
        {
            if (isClosed) return;
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new System.Action(() =>
            {
                if (isClosed) return;
                while (entries.Count >= MaxEntries) entries.RemoveAt(0);
                entries.Add(entry);
                if (grid.Items.Count > 0) grid.ScrollIntoView(grid.Items[grid.Items.Count - 1]);
            }));
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "Log text (*.txt)|*.txt|CSV (*.csv)|*.csv", FileName = "SnipBasic-live-log-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt" };
            if (dialog.ShowDialog(this) != true) return;
            var csv = Path.GetExtension(dialog.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase);
            var builder = new StringBuilder();
            foreach (var entry in entries)
            {
                if (csv) builder.Append('"').Append(entry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append("\",\"").Append((entry.Target ?? "").Replace("\"", "\"\"")).Append("\",\"").Append((entry.Type ?? "").Replace("\"", "\"\"")).Append("\",\"").Append((entry.Message ?? "").Replace("\"", "\"\"")).AppendLine("\"");
                else builder.Append(entry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" | ").Append(entry.Target).Append(" | ").Append(entry.Type).Append(" | ").AppendLine(entry.Message);
            }
            File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));
        }

        private void OnClosed(object sender, EventArgs e)
        {
            isClosed = true;
            RuntimeLogService.Detach(Receive);
            entries.Clear();
        }
    }
}
