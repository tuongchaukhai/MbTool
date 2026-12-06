using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Drawing;
using System.ComponentModel;


namespace SnipBasic
{
    public class PhoneModel : INotifyPropertyChanged
    {
        public Process Process { get; set; }
        public string AdbId { get; set; }
        public string Type { get; set; }
        private string _action;
        public string Action
        {
            get { return _action; }
            set
            {
                if (_action != value)
                {
                    _action = value;
                    OnproertyChanged("Action");
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnproertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TimerSet timerSet; //mỗi Phone đều có riêng các timer
        public IMGSearch imgSearch = new IMGSearch(); //..
        public Action action = new Action(); // ..
        public IntPtr hWnd = IntPtr.Zero;
        public Color targetColor = Color.FromArgb(171, 171, 171);
        public int clickcount, clickcountmax, y, violetaSound = 0, violeta, violetamax;
        public Point xpoint1, xpoint2, xpoint3, xpoint4, xpoint5, xpoint6, xpoint7, xpoint8;
        public SoundPlayer soundP = new SoundPlayer(@".musics\music.wav");
    }

    public class PhoneData 
    {
        public static ObservableCollection<PhoneModel> phoneList = new ObservableCollection<PhoneModel>(); //Mấy collection này là dùng để chứa tập hợp các <...> 

        public static string[] Types { get; } = new[]
        {
            "SNIP",
            "SNIP_1Line",
            "SNIP_TEST"
        };

        public void AddPhone()
        {
            Process[] processes = Process.GetProcessesByName(Setting.ProcessName); //lấy processName từ class Setting
                                                                                   //Duyệt tìm xem có process nào chưa tồn tại trong phoneList không, có thì cho vào notInPhoneList
                                                                                   //var notInPhoneList = processes.Where(p => !phoneList.Any(phone => phone.Process.MainWindowHandle == p.MainWindowHandle));
            var notInPhoneList = processes.Where(p => !phoneList.Any(phone => phone.Process.MainWindowTitle == p.MainWindowTitle) && p.MainWindowHandle != IntPtr.Zero && p.MainWindowTitle.Length > 0);
            var phonesToAdd = notInPhoneList.Select(phoneProcess => new PhoneModel
            {
                Process = phoneProcess,
                hWnd = phoneProcess.MainWindowHandle,
                Type = GetPhoneType(phoneProcess.MainWindowTitle),
                Action = "START"
            }).ToList();
            string GetPhoneType(string windowTitle)
            {
                switch (windowTitle)
                {
                    default:
                        return "SNIP";
                }
            }
            foreach (var phone in phonesToAdd)
            {
                phone.timerSet = new TimerSet(phone);
                phoneList.Add(phone);
            }
        }   
        public void RemovePhone()
        {
            Process[] processes = Process.GetProcessesByName(Setting.ProcessName);

            //tìm những phone nào trong phoneList không còn tồn tại trong process (tức là đã tắt) thì sẽ cho hết vào phoneModelsNotRunning
            var phoneModelsNotRunning = phoneList.Where(phone => !processes.Any(process => process.MainWindowHandle == phone.Process.MainWindowHandle)).ToList();

            phoneModelsNotRunning.ForEach(phone => phone.timerSet.TimerStopAll()); //mỗi cái trong phoneModelsNotRunning sẽ thực hiện TimerStop
            foreach (var phone in phoneModelsNotRunning)
            {
                phoneList.Remove(phone);
            }
        }
    }
}
