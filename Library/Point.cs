namespace Library
{
    class Point
    {
        int X;
        int Y;
        internal Point(int x, int y) => (X, Y) = (x, y);
        public static Point operator +(Point p1, Point p2) => new Point(p1.X + p2.X, p1.Y + p2.Y);
        public static Point operator -(Point p1, Point p2) => new Point(p1.X - p2.X, p1.Y - p2.Y);
        public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);
    }
}