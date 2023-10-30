using Library;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System;

namespace PictureCreation
{
    public class MainFormHelpers
    {
        public Brush brush;
        public Pen pen;
        public Color bgColor = Color.Transparent;
        public bool ShowPen = false;
        public Shape shape = Shape.Square;
        private readonly Dictionary<string, Shape> theShapes;

        public MainFormHelpers()
        {
            theShapes = new();
            foreach (Shape s in Enum.GetValues<Shape>())
            {
                theShapes.Add(s.ToString(), s);
            }
            brush = Brushes.Transparent;
            pen = Pens.Black;
        }

        public enum Shape
        {
            Square,
            Hexagon,
            Circle,
        }
        public bool TryChangeShape(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            bool x = Enum.TryParse(input, out Shape temp);
            if (x)
                this.shape = temp;
            return x;
        }
        public void Draww(PaintEventArgs e)
        {
            Graphics screen = e.Graphics;
            screen.Clear(bgColor);

            Rectangle DrawRect = e.ClipRectangle;

            switch (shape)
            {
                case Shape.Hexagon:
                    DrawHexagon(screen, DrawRect);
                    break;
                case Shape.Circle:
                    DrawCircle(screen, DrawRect);
                    break;
                case Shape.Square:
                    DrawSquare(screen, DrawRect);
                    break;
                default:
                    break;
            }
            return;
        }

        private void DrawHexagon(Graphics screen, Rectangle rect)
        {
            Rectangle DrawRect = rect;
            FillMode fm = FillMode.Winding;
            GraphicsPath path = new();
            path.Reset();
            var hexagoncreater = new HexagonCreater();
            float w = (float)DrawRect.Width;
            float h = (float)DrawRect.Height;
            path.AddLines(hexagoncreater.CreateHexagon(DrawRect));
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
        }

        private void DrawCircle(Graphics screen, Rectangle DrawRect)
        {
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
        }

        private void DrawSquare(Graphics screen, Rectangle DrawRect)
        {
            screen.FillRectangle(brush, DrawRect);
            Debug.WriteLine("canvas Beign drawn");
            if (ShowPen)
            {
                if (pen != null)
                {
                    screen.DrawRectangle(pen, DrawRect);
                }
            }
        }
    }

}