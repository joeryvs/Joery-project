using System.Drawing.Imaging;
namespace PictureCreation
{
    public static class Funcs
    {

        static Random random = new Random();

        private static string dirPath = "ZesHoekMap40_2";

        public static string DirPath { get => dirPath; set => dirPath = value; }

        public static void ToSave(string nameOfFile, PictureBox canv)
        {
            Bitmap b = new Bitmap(canv.Width, canv.Height);
            canv.DrawToBitmap(b, new Rectangle(0, 0, canv.Width, canv.Height));
            b.MakeTransparent();
            ActualSaving(b, nameOfFile);
        }

        public static void ToSave(string nameOfFile, Graphics gr)
        {
            RectangleF t = gr.ClipBounds;
            Bitmap b = new Bitmap((int)t.Width,(int)t.Height,gr);
            
            b.MakeTransparent();
            ActualSaving(b, nameOfFile);
        }

        public static void ActualSaving(Bitmap b, string fill, ImageFormat format)
        {;
            string extens = format.ToString();
            if (!Directory.Exists(DirPath)) Directory.CreateDirectory(DirPath);
            string filename = Path.Combine(DirPath, fill + $".{extens}");
            b.Save(filename, format);
        }

        public static void ActualSaving(Bitmap d, string p) => ActualSaving(d, p, ImageFormat.Png);

        public static PointF[] CreateHexagon(float w, float h, bool tupe = true)
        {
            const float angle = MathF.PI / 180 * 60;
            float cosinus = MathF.Cos(angle);
            PointF[] listt = new PointF[7];
            float centX = w / 2;
            float centY = h / 2;
            float yOff = (tupe)  ? (cosinus * centX) :  (h / 4f) ;
            listt[0] = new PointF(centX, 0);
            listt[1] = new PointF(w, centY - yOff);
            listt[2] = new PointF(w, centY + yOff);
            listt[3] = new PointF(centX, h);
            listt[4] = new PointF(0, centY + yOff);
            listt[5] = new PointF(0, centY - yOff);
            listt[6] = new PointF(centX, 0);
            return listt;
        }


        public static string randomstr()
        {
            long t = random.Next();
            string p = t.ToString();
            return "unique_" + p;
        }
    }
}