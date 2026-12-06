using System.IO;

namespace SnipBasic
{
    public class Setting
    {

        public static string ProcessName = "memu";
        public static int DelayBuy { get; } = int.Parse(File.ReadAllText(@".settings\DelayBuy.txt").Trim());
        public static int DelayCheckShop { get; } = int.Parse(File.ReadAllText(@".settings\DelayClick.txt").Trim());
        public static int DelayClick { get; } = int.Parse(File.ReadAllText(@".settings\DelayClick.txt").Trim());
        public static int DelayCheckWhileSnip { get; } = int.Parse(File.ReadAllText(@".settings\DelayCheckWhileSnip.txt").Trim());
        public static int PhoneCount { get; } = int.Parse(File.ReadAllText(@".settings\PhoneCount.txt").Trim());
        public static int QuitGameVioleta { get; } = int.Parse(File.ReadAllText(@".settings\QuitGameVioleta.txt").Trim());
        public static int XClick { get; } = int.Parse(File.ReadAllText(@".settings\XClick.txt").Trim());
        public static int YClick { get; } = int.Parse(File.ReadAllText(@".settings\YClick.txt").Trim());
        public static int YSnipType { get; } = int.Parse(File.ReadAllText(@".settings\YSnipType.txt").Trim());
        public static int OneHour { get; } = int.Parse(File.ReadAllText(@".settings\1h.txt").Trim());
        public static int Refresh { get; } = int.Parse(File.ReadAllText(@".settings\Refresh.txt").Trim());

        public static int DelayProcess = 1500;
    }
}
