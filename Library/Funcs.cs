using System.Drawing.Imaging;

namespace Library
{
    public class HexagonCreater
    {
        public PointF[] CreateHexagon(float w, float h)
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
    }
    public static class RandomExtensions
    {
        public static string UniqueString(this Random r)
        {
            long t = r.Next();
            string p = t.ToString();
            return "unique_" + p;
        }
    }
        
}