using Emgu.CV;
using Emgu.CV.Structure;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SnipBasic
{
    public class IMGSource
    {
        private const string ScansPath = @".scans\";
        // Must be initialized before the static image properties below call GetImage.
        private static readonly ConditionalWeakTable<Image<Bgr, byte>, ImageName> ImageNames = new ConditionalWeakTable<Image<Bgr, byte>, ImageName>();
        private sealed class ImageName { public string Value; }


        public static Image<Bgr, byte> Confirm { get; } = GetImage("Confirm.bmp");
        public static Image<Bgr, byte> XPackage1 { get; } = GetImage("XPackage1.bmp");
        public static Image<Bgr, byte> XPackage2 { get; } = GetImage("XPackage2.bmp");
        public static Image<Bgr, byte> Violet1 { get; } = GetImage("Violet1.bmp");
        public static Image<Bgr, byte> Violet2 { get; } = GetImage("Violet2.bmp");


        #region Relog
        public static Image<Bgr, byte> Patch { get; } = GetImage("Relog\\Patch.bmp");
        public static Image<Bgr, byte> PlayGame { get; } = GetImage("Relog\\PlayGame.bmp");
        public static Image<Bgr, byte> MapleIcon { get; } = GetImage("Relog\\Mapleicon.bmp");
        public static Image<Bgr, byte> MapleIconBar { get; } = GetImage("Relog\\MapleiconBar.bmp");
        public static Image<Bgr, byte> ExitGame { get; } = GetImage("Relog\\ExitGame.bmp");
        public static Image<Bgr, byte> Package { get; } = GetImage("Relog\\Package.bmp");
        public static Image<Bgr, byte> InGame { get; } = GetImage("Relog\\InGame.bmp");
        public static Image<Bgr, byte> InGameNLX { get; } = GetImage("Relog\\InGameNLX.bmp");
        public static Image<Bgr, byte> Ready { get; } = GetImage("Relog\\Ready.bmp");
        public static Image<Bgr, byte> ReadyNLX { get; } = GetImage("Relog\\ReadyNLX.bmp");
        public static Image<Bgr, byte> HotNew { get; } = GetImage("Relog\\Hot&New.bmp");
        public static Image<Bgr, byte> Update { get; } = GetImage("Relog\\Update.bmp");
        public static Image<Bgr, byte> PetEnd { get; } = GetImage("Relog\\PetEnd.bmp");
        public static Image<Bgr, byte> PetEnd2 { get; } = GetImage("Relog\\PetEnd2.bmp");
        public static Image<Bgr, byte> CharacterScreen { get; } = GetImage("Relog\\CharacterScreen.bmp");
        public static Image<Bgr, byte> NewPlayer14Day { get; } = GetImage("Relog\\NewPlayer14Day.bmp");
        public static Image<Bgr, byte> Monthly { get; } = GetImage("Relog\\MonthlyAttendance.bmp");
        public static Image<Bgr, byte> Exit2 { get; } = GetImage("Relog\\Exit2.bmp");
        public static Image<Bgr, byte> ButtonNewContent { get; } = GetImage("Relog\\ButtonNewContent.bmp");
        public static Image<Bgr, byte> Die2 { get; } = GetImage("Relog\\Die2.bmp");
        public static Image<Bgr, byte> ABresult { get; } = GetImage("Relog\\ABresult.bmp");
        public static Image<Bgr, byte> PtInvitation { get; } = GetImage("Relog\\PtInvitation.bmp");
        public static Image<Bgr, byte> SkipTutorial { get; } = GetImage("Relog\\SkipTutorial.bmp");
        public static Image<Bgr, byte> Notice { get; } = GetImage("Relog\\Notice.bmp");
        public static Image<Bgr, byte> AroundTheWorld { get; } = GetImage("Relog\\AroundTheWorld.bmp");
        public static Image<Bgr, byte> Attend { get; } = GetImage("Relog\\Attend.bmp");


        #endregion

        #region TS
        public static Image<Bgr, byte> Found { get; } = GetImage("TS\\Found.bmp");
        public static Image<Bgr, byte> FoundCheck { get; } = GetImage("TS\\FoundCheck.bmp");
        public static Image<Bgr, byte> Buy { get; } = GetImage("TS\\Buy.bmp");
        public static Image<Bgr, byte> BuyConfirm { get; } = GetImage("TS\\BuyConfirm.bmp");
        public static Image<Bgr, byte> Knuckle { get; } = GetImage("TS\\Knuckle.bmp");
        public static Image<Bgr, byte> NotArmor { get; } = GetImage("TS\\NotArmor.bmp");
        public static Image<Bgr, byte> Off { get; } = GetImage("TS\\Off.bmp");
        public static Image<Bgr, byte> Display { get; } = GetImage("TS\\Display.bmp");
        public static Image<Bgr, byte> TSS { get; } = GetImage("TS\\TS.bmp");
        public static Image<Bgr, byte> TradeStation { get; } = GetImage("TS\\TradeStation.bmp");
        public static Image<Bgr, byte> Setting { get; } = GetImage("TS\\Setting.bmp");
        #endregion

        #region XIcon
        //public static Image<Bgr, byte> XIcon10 { get; } = GetImage("XIcon\\Xicon10.bmp");
        public static Image<Bgr, byte> XIcon11 { get; } = GetImage("XIcon\\Xicon11.bmp");
        //public static Image<Bgr, byte> XIcon12 { get; } = GetImage("XIcon\\Xicon12.bmp");
        //public static Image<Bgr, byte> XIcon13 { get; } = GetImage("XIcon\\Xicon13.bmp");
        //public static Image<Bgr, byte> XIcon14 { get; } = GetImage("XIcon\\Xicon14.bmp");
        //public static Image<Bgr, byte> XIcon15 { get; } = GetImage("XIcon\\Xicon15.bmp");
        //public static Image<Bgr, byte> XIcon16 { get; } = GetImage("XIcon\\Xicon16.bmp");
        //public static Image<Bgr, byte> XIcon17 { get; } = GetImage("XIcon\\Xicon17.bmp");
        //public static Image<Bgr, byte> XIcon18 { get; } = GetImage("XIcon\\Xicon18.bmp");
        //public static Image<Bgr, byte> XIcon19 { get; } = GetImage("XIcon\\Xicon19.bmp");
        //public static Image<Bgr, byte> XIcon20 { get; } = GetImage("XIcon\\Xicon20.bmp");

        public static Image<Bgr, byte> XThin { get; } = GetImage("XIcon\\XThin.bmp");
        public static Image<Bgr, byte> XMedium { get; } = GetImage("XIcon\\XMedium.bmp");
        public static Image<Bgr, byte> XBig { get; } = GetImage("XIcon\\XBig.bmp");
        public static Image<Bgr, byte> XLarge { get; } = GetImage("XIcon\\XLarge.bmp");


        #endregion

        public static string GetImageName(Image<Bgr, byte> image)
        {
            ImageName name;
            return image != null && ImageNames.TryGetValue(image, out name) ? name.Value : "Ảnh mẫu";
        }

        private static Image<Bgr, byte> GetImage(string imageName)
        {
            //if (!imageDict.ContainsKey(imageName))
            //{
            var image = new Image<Bgr, byte>(ScansPath + imageName);
            ImageNames.Add(image, new ImageName { Value = System.IO.Path.GetFileNameWithoutExtension(imageName) });
            //    imageDict[imageName] = image;
            //}
            return image; //imageDict[imageName];
        }


    }
}
