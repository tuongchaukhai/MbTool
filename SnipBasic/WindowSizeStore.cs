using System;
using System.Globalization;
using System.IO;

namespace SnipBasic
{
    internal static class WindowSizeStore
    {
        private static string FilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SnipBasic", "window-size.ini"); }
        }

        public static bool TryLoad(out double width, out double height)
        {
            width = height = 0;
            try
            {
                var values = File.ReadAllLines(FilePath);
                return values.Length >= 2 &&
                    Double.TryParse(values[0], NumberStyles.Float, CultureInfo.InvariantCulture, out width) &&
                    Double.TryParse(values[1], NumberStyles.Float, CultureInfo.InvariantCulture, out height) &&
                    width > 0 && height > 0;
            }
            catch { return false; }
        }

        public static void Save(double width, double height)
        {
            try
            {
                var directory = Path.GetDirectoryName(FilePath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                File.WriteAllLines(FilePath, new[] { width.ToString("0.##", CultureInfo.InvariantCulture), height.ToString("0.##", CultureInfo.InvariantCulture) });
            }
            catch { }
        }
    }
}
