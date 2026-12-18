using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Lab6Ipc;

namespace Object3
{
    public partial class Form1 : Form
    {
        private double[] values = Array.Empty<double>();
        private readonly Label lblStatus = new Label();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Text = "Object3";
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(500, 180);
            this.Size = new Size(560, 420);

            lblStatus.Dock = DockStyle.Top;
            lblStatus.Height = 28;
            lblStatus.Text = "Очікування даних з Clipboard...";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            this.Controls.Add(lblStatus);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == IpcHelper.MSG_OBJ3_START)
            {
                LoadFromClipboard();
            }
            else if (m.Msg == IpcHelper.MSG_CLOSE_ALL)
            {
                Application.Exit();
            }

            base.WndProc(ref m);
        }

        private void LoadFromClipboard()
        {
            if (!Clipboard.ContainsText())
            {
                lblStatus.Text = "Clipboard порожній!";
                return;
            }

            string text = Clipboard.GetText();
            string[] lines = text.Split(new[] { "\r\n", "\n", " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
            List<double> list = new List<double>();

            foreach (string line in lines)
            {
                if (double.TryParse(line.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v))
                {
                    list.Add(v);
                }
            }

            values = list.ToArray();
            lblStatus.Text = $"Побудовано графік для {values.Length} точок (y = значення, x = індекс).";
            this.Invalidate();

            IntPtr lab6Hwnd = IpcHelper.FindWindow(null, "Lab6");
            if (lab6Hwnd != IntPtr.Zero)
            {
                IpcHelper.PostMessage(lab6Hwnd, IpcHelper.MSG_OBJ3_DONE, IntPtr.Zero, IntPtr.Zero);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (values.Length == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int marginLeft = 55;
            int marginRight = 25;
            int marginTop = 45;
            int marginBottom = 40;

            int w = this.ClientSize.Width - marginLeft - marginRight;
            int h = this.ClientSize.Height - marginTop - marginBottom;
            if (w <= 20 || h <= 20) return;

            double minY = values[0];
            double maxY = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < minY) minY = values[i];
                if (values[i] > maxY) maxY = values[i];
            }
            if (Math.Abs(maxY - minY) < 1e-6)
            {
                minY -= 1;
                maxY += 1;
            }

            int axisX = marginLeft;
            int axisY = marginTop + h;

            using (Pen axisPen = new Pen(Color.Black, 2))
            {
                g.DrawLine(axisPen, axisX, marginTop, axisX, axisY);
                g.DrawLine(axisPen, axisX, axisY, axisX + w, axisY);
            }

            using (Font f = new Font("Segoe UI", 8))
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            {
                int yTicks = 5;
                for (int i = 0; i <= yTicks; i++)
                {
                    double yVal = minY + (maxY - minY) * i / yTicks;
                    float py = axisY - (float)h * i / yTicks;
                    g.DrawLine(gridPen, axisX, py, axisX + w, py);
                    g.DrawString(yVal.ToString("F1"), f, Brushes.Black, 6, py - 7);
                }

                int stepX = Math.Max(1, values.Length / 10);
                for (int i = 0; i < values.Length; i += stepX)
                {
                    float px = values.Length == 1
                        ? axisX + w / 2f
                        : axisX + (float)w * i / (values.Length - 1);
                    g.DrawString(i.ToString(), f, Brushes.Black, px - 6, axisY + 6);
                }

                g.DrawString("y", f, Brushes.Black, axisX - 18, marginTop - 16);
                g.DrawString("x", f, Brushes.Black, axisX + w + 6, axisY - 8);
            }

            PointF[] pts = new PointF[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                float px = values.Length == 1
                    ? axisX + w / 2f
                    : axisX + (float)w * i / (values.Length - 1);
                float py = axisY - (float)((values[i] - minY) / (maxY - minY) * h);
                pts[i] = new PointF(px, py);
            }

            using (Pen linePen = new Pen(Color.Blue, 2))
            {
                if (pts.Length > 1)
                    g.DrawLines(linePen, pts);
            }

            foreach (PointF p in pts)
            {
                g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
            }
        }
    }
}