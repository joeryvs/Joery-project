using System.Drawing.Imaging;

namespace Library
{
    public static class Funcs
    {

        static Random random = new Random();

        private static string dirPath = "ZesHoekMap40_2";

        public static string DirPath { get => dirPath; set => dirPath = value; }

        public static void ToSave(string nameOfFile, PictureBox canv)
        {
            Bitmap b = new Bitmap(canv.Width, canv.Height);
            canv.DrawToBitmap(b, new Rectangle(Point.Empty,canv.Size));
            //b.MakeTransparent();
            bool isSolidColor = false;
            if (!isSolidColor)
            {
                b.MakeTransparent();
            }
            ActualSaving(b, nameOfFile);
        }

        public static void ToSave(string nameOfFile, Graphics gr)
        {
            RectangleF t = gr.ClipBounds;
            Bitmap b = new Bitmap((int)t.Width, (int)t.Height, gr);

            b.MakeTransparent();
            ActualSaving(b, nameOfFile);
        }

        public static void ActualSaving(Bitmap b, string fill, ImageFormat format)
        {
            string extens = format.ToString();
            if (!Directory.Exists(DirPath)) Directory.CreateDirectory(DirPath);
            string filename = Path.Combine(DirPath, fill + $".{extens}");
            b.Save(filename, format);
        }

        public static void ActualSaving(Bitmap d, string p) => ActualSaving(d, p, ImageFormat.Png);

        public static PointF[] CreateHexagon(float w, float h)
        {
            const float angle = MathF.PI / 180 * 60;
            float cosinus = MathF.Cos(angle);
            float centX = w / 2;
            float centY = h / 2;
            float yOff = h / 4f;
            List<PointF> points = new();
            points.Add(new PointF(centX, 0));
            points.Add(new PointF(w, centY - yOff));
            points.Add(new PointF(w, centY + yOff));
            points.Add(new PointF(centX, h));
            points.Add(new PointF(0, centY + yOff));
            points.Add(new PointF(0, centY - yOff));
            points.Add(new PointF(centX, 0));
            return points.ToArray();
        }


        public static string randomstr()
        {
            long t = random.Next();
            string p = t.ToString();
            return "unique_" + p;
            
        }
    }
}