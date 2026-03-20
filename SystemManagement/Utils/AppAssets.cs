using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SystemManagement
{
    public static class AppAssets
    {
        private const string LogoPngFile = "logo_admin_hanaka.png";
        private const string LogoIcoFile = "logo_admin_hanaka.ico";

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public static string GetAssetPath(string fileName)
        {
            string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", fileName);
            if (File.Exists(outputPath))
                return outputPath;

            string devPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\assets\", fileName));

            if (File.Exists(devPath))
                return devPath;

            throw new FileNotFoundException("Không tìm thấy file assets: " + fileName);
        }

        public static Image LoadLogoImage()
        {
            string path = GetAssetPath(LogoPngFile);
            using var img = Image.FromFile(path);
            return new Bitmap(img);
        }

        public static Icon LoadFormIcon()
        {
            try
            {
                string icoPath = GetAssetPath(LogoIcoFile);
                return new Icon(icoPath);
            }
            catch
            {
                using var img = LoadLogoImage();
                using var bmp = new Bitmap(img, new Size(64, 64));

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    return (Icon)Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }
        }

        public static void ApplyFormIcon(Form form)
        {
            form.Icon = LoadFormIcon();
        }

        public static void ApplyPictureLogo(PictureBox pictureBox)
        {
            var oldImage = pictureBox.Image;
            pictureBox.Image = LoadLogoImage();
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            oldImage?.Dispose();
        }
    }
}