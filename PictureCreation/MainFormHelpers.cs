using Library;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace PictureCreation
{
    public class MainFormHelpers
    {
        public Brush brush;
        public Pen pen;
        public Color bgColor;
        public bool ShowPen = false;
        public Shape shape = Shape.Hexagon;
        Dictionary<string, Shape> theShapes;

        public MainFormHelpers()
        {
            theShapes = new();
            for (int i = 0; i < 3; i++)
            {
                Shape s = (Shape)i;
                theShapes.Add(s.ToString(), s);
            }
            pen = Pens.Black;
        }

        public enum Shape
        {
            Hexagon,
            Circle,
            Square,
        }
        public void ChangeShape(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return;
            }
            bool x = Enum.TryParse(input, out this.shape);
        }
        public void Draww(PaintEventArgs e)
        {
            Graphics screen = e.Graphics;
            screen.Clear(bgColor);

            Rectangle DrawRect = e.ClipRectangle;
            FillMode fm = FillMode.Winding;
            float w = (float)DrawRect.Width;
            float h = (float)DrawRect.Height;
            var hexagoncreater = new HexagonCreater();
            switch (shape)
            {
                case Shape.Hexagon:
                    GraphicsPath path = new();
                    path.Reset();
                    path.AddLines(hexagoncreater.CreateHexagon(w, h));
                    path.FillMode = fm;
                    if (brush != null)
                    {
                        screen.FillPath(brush, path);
                        Debug.WriteLine("canvas Beign drawn");

                    }
                    if (ShowPen)
                    {
                        if (pen != null)
                        {
                            screen.DrawPath(pen, path);

                        }
                    }
                    Debug.WriteLine("canvas succesfull drawn");
                    break;
                case Shape.Circle:
                    if (brush != null)
                    {
                        screen.FillEllipse(brush, DrawRect);
                        Debug.WriteLine("canvas Beign drawn");

                    }
                    if (ShowPen)
                    {
                        if (pen != null)
                        {
                            screen.DrawEllipse(pen, DrawRect);
                        }
                    }
                    break;
                case Shape.Square:
                    screen.FillRectangle(brush, DrawRect);
                    Debug.WriteLine("canvas Beign drawn");
                    if (ShowPen)
                    {
                        if (pen != null)
                        {
                            screen.DrawRectangle(pen, DrawRect);
                        }
                    }
                    break;
                default:
                    break;
            }
            //Funcs.DirPath = OutputDirString.Text;
            return;
        }
        public static void Draw(PaintEventArgs e, Color bgColor, Brush brush, Pen pen, bool checkbox)
        {
            Debug.WriteLine("canvas Beign drawn");
            Graphics screen = e.Graphics;
            screen.Clear(bgColor);

            Rectangle DrawRect = e.ClipRectangle;
            System.Drawing.Drawing2D.FillMode fm = System.Drawing.Drawing2D.FillMode.Winding;
            float w = (float)DrawRect.Width;
            float h = (float)DrawRect.Height;

            GraphicsPath path = new();
            path.Reset();
            var hexagonCreater = new HexagonCreater();
            path.AddLines(hexagonCreater.CreateHexagon(w, h));
            path.FillMode = fm;
            if (brush != null)
            {
                screen.FillPath(brush, path);
            }
            if (checkbox)
            {
                if (pen != null)
                {
                    screen.DrawPath(pen, path);
                }
            }
            Debug.WriteLine("canvas succesfull drawn");
            return;
        }
    }
}