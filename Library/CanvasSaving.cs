using System.Drawing.Imaging;

namespace Library
{
    public class CanvasSaving
    {
        private readonly Random random = new Random();
        public CanvasSaving(string dirPath)
        {
            DirPath = dirPath;
        }
        public string DirPath { get; set; } = "ZesHoekMap40_2";

        public void ToSave(string nameOfFile, PictureBox canv, ImageFormat? format = null)
        {
            Bitmap b = new Bitmap(canv.Width, canv.Height);
            b.MakeTransparent();
            canv.DrawToBitmap(b, new Rectangle(Point.Empty, canv.Size));
            b.MakeTransparent();
            if (format is null) format = ImageFormat.Png;
            ActualSaving(b, nameOfFile,format);
        }

        public void ActualSaving(Bitmap b, string fill, ImageFormat format)
        {
            string extens = format.ToString();
            if (!Directory.Exists(DirPath)) Directory.CreateDirectory(DirPath);
            string filename = Path.Combine(DirPath, fill + $".{extens}");
            b.Save(filename, format);
        }

        public void ActualSaving(Bitmap b, string p) => ActualSaving(b, p, ImageFormat.Png);
    }
}