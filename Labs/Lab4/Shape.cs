using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab4
{
    public abstract class Shape
    {
        protected int x1, y1, x2, y2;

        public int X1 { get => x1; set => x1 = value; }
        public int Y1 { get => y1; set => y1 = value; }
        public int X2 { get => x2; set => x2 = value; }
        public int Y2 { get => y2; set => y2 = value; }

        public void SetCoords(int x1, int y1, int x2, int y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }

        protected Pen CreatePen(bool isRubber)
        {
            Pen pen = new Pen(Color.Black, 1);
            if (isRubber)
            {
                pen.DashStyle = DashStyle.Dash;
            }
            return pen;
        }

        public abstract void Show(Graphics g, bool isRubber = false);
    }

    public class PointShape : Shape
    {
        public override void Show(Graphics g, bool isRubber = false)
        {
            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                g.FillRectangle(brush, x1, y1, 3, 3);
            }
        }
    }

    public class LineShape : Shape
    {
        public override void Show(Graphics g, bool isRubber = false)
        {
            using (Pen pen = CreatePen(isRubber))
            {
                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }
    }

    public class RectShape : Shape
    {
        public override void Show(Graphics g, bool isRubber = false)
        {
            using (Pen pen = CreatePen(isRubber))
            {
                int left = Math.Min(x1, x2);
                int top = Math.Min(y1, y2);
                int width = Math.Abs(x2 - x1);
                int height = Math.Abs(y2 - y1);

                g.DrawRectangle(pen, left, top, width, height);
            }
        }
    }

    public class EllipseShape : Shape
    {
        public override void Show(Graphics g, bool isRubber = false)
        {
            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);

            int left = x1 - rx;
            int top = y1 - ry;
            int width = 2 * rx;
            int height = 2 * ry;

            using (Pen pen = CreatePen(isRubber))
            {
                if (!isRubber)
                {
                    using (SolidBrush brush = new SolidBrush(Color.Pink))
                    {
                        g.FillEllipse(brush, left, top, width, height);
                    }
                }
                g.DrawEllipse(pen, left, top, width, height);
            }
        }
    }

    public class LineOOShape : Shape
    {
        private readonly LineShape line = new LineShape();
        private readonly EllipseShape startCircle = new EllipseShape();
        private readonly EllipseShape endCircle = new EllipseShape();
        private const int Radius = 8;

        public override void Show(Graphics g, bool isRubber = false)
        {
            line.SetCoords(x1, y1, x2, y2);
            line.Show(g, isRubber);

            startCircle.SetCoords(x1, y1, x1 + Radius, y1 + Radius);
            startCircle.Show(g, isRubber);

            endCircle.SetCoords(x2, y2, x2 + Radius, y2 + Radius);
            endCircle.Show(g, isRubber);
        }
    }

    public class CubeShape : Shape
    {
        private readonly RectShape frontRect = new RectShape();
        private readonly RectShape backRect = new RectShape();
        private readonly LineShape edge1 = new LineShape();
        private readonly LineShape edge2 = new LineShape();
        private readonly LineShape edge3 = new LineShape();
        private readonly LineShape edge4 = new LineShape();

        public override void Show(Graphics g, bool isRubber = false)
        {
            int left = Math.Min(x1, x2);
            int top = Math.Min(y1, y2);
            int right = Math.Max(x1, x2);
            int bottom = Math.Max(y1, y2);

            int dx = Math.Max(15, (right - left) / 4);
            int dy = Math.Max(15, (bottom - top) / 4);

            frontRect.SetCoords(left, top, right, bottom);
            backRect.SetCoords(left + dx, top - dy, right + dx, bottom - dy);

            edge1.SetCoords(left, top, left + dx, top - dy);
            edge2.SetCoords(right, top, right + dx, top - dy);
            edge3.SetCoords(left, bottom, left + dx, bottom - dy);
            edge4.SetCoords(right, bottom, right + dx, bottom - dy);

            frontRect.Show(g, isRubber);
            backRect.Show(g, isRubber);
            edge1.Show(g, isRubber);
            edge2.Show(g, isRubber);
            edge3.Show(g, isRubber);
            edge4.Show(g, isRubber);
        }
    }
}