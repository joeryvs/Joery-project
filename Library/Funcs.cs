namespace Library
{
    public class HexagonCreater
    {
        public PointF[] CreateHexagon(RectangleF rect)
        {
            float w = rect.Width;
            float h = rect.Height;
            float x = rect.X;
            float y = rect.Y;
            float centX = x + (w / 2);
            float centY = y + (h / 2);
            float yOff = h / 4f;
            List<PointF> points = new();
            points.Add(new PointF(centX, y));
            points.Add(new PointF(x + w, centY - yOff));
            points.Add(new PointF(x + w, centY + yOff));
            points.Add(new PointF(centX, y + h));
            points.Add(new PointF(x, centY + yOff));
            points.Add(new PointF(x, centY - yOff));
            points.Add(new PointF(centX, y));
            return points.ToArray();
        }
        public PointF[] CreateHexagon(float w, float h)
        {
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