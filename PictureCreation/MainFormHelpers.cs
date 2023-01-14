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
        public Shape shape = Shape.hexogon;

        public enum Shape
        {
            hexogon,
            circle,
            square,
        }
        public void Draww(PaintEventArgs e)
        {
            Debug.WriteLine("canvas Beign drawn");
            Graphics screen = e.Graphics;
            screen.Clear(bgColor);

            Rectangle DrawRect = e.ClipRectangle;
            FillMode fm = FillMode.Winding;
            float w = (float)DrawRect.Width;
            float h = (float)DrawRect.Height;
            switch (shape)
            {
                case Shape.hexogon:
                    break;
            GraphicsPath path = new();
            path.Reset();
            path.AddLines(Funcs.CreateHexagon(w, h));
            path.FillMode = fm;
            if (brush != null)
            {
                screen.FillPath(brush, path);
            }
            if (ShowPen)
            {
                if (pen != null)
                {
                    screen.DrawPath(pen, path);
                }
            }
            Debug.WriteLine("canvas succesfull drawn");
                case Shape.circle:
                    if (brush != null)
                    {
                        screen.FillEllipse(brush, DrawRect);
                    }
                    if (ShowPen)
                    {
                        if (pen != null)
                        {
                            screen.DrawEllipse(pen, DrawRect);
                        }
                    }
                    break;
                case Shape.square:
                    if (brush != null)
                    {
                        screen.FillRectangle(brush, DrawRect);
                    }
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
            path.AddLines(Funcs.CreateHexagon(w, h));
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
            //Funcs.DirPath = OutputDirString.Text;
            return;
        }
    }
}