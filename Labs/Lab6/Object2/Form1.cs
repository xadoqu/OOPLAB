using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Lab6Ipc;

namespace Object2
{
    public partial class Form1 : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblStatus = new Label();
        private readonly Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.Text = "Object2";
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(20, 180);
            this.Size = new Size(460, 420);

            lblStatus.Dock = DockStyle.Top;
            lblStatus.Height = 28;
            lblStatus.Text = "Очікування даних від Lab6...";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(grid);
            this.Controls.Add(lblStatus);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == IpcHelper.WM_COPYDATA)
            {
                string? data = IpcHelper.ReadString(m.LParam);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    HandleParams(data);
                }
            }
            else if (m.Msg == IpcHelper.MSG_CLOSE_ALL)
            {
                Application.Exit();
            }

            base.WndProc(ref m);
        }

        private void HandleParams(string data)
        {
            string[] parts = data.Split(';');
            if (parts.Length != 3) return;

            if (!int.TryParse(parts[0], out int n) || n <= 0) return;
            if (!double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double min)) return;
            if (!double.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out double max)) return;
            if (min > max) (min, max) = (max, min);

            double[] vector = new double[n];
            for (int i = 0; i < n; i++)
            {
                vector[i] = Math.Round(min + rnd.NextDouble() * (max - min), 2);
            }

            int cols = Math.Min(5, n);
            int rows = (int)Math.Ceiling((double)n / cols);

            grid.Columns.Clear();
            grid.Rows.Clear();
            for (int c = 0; c < cols; c++)
                grid.Columns.Add($"c{c}", $"c{c}");
            grid.Rows.Add(rows);

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                int r = i / cols;
                int c = i % cols;
                string valStr = vector[i].ToString("F2", CultureInfo.InvariantCulture);
                grid.Rows[r].Cells[c].Value = valStr;
                sb.AppendLine(valStr);
            }

            Clipboard.SetText(sb.ToString());
            lblStatus.Text = $"Згенеровано {n} чисел [{min}; {max}], записано в Clipboard.";

            IntPtr lab6Hwnd = IpcHelper.FindWindow(null, "Lab6");
            if (lab6Hwnd != IntPtr.Zero)
            {
                IpcHelper.PostMessage(lab6Hwnd, IpcHelper.MSG_OBJ2_DONE, IntPtr.Zero, IntPtr.Zero);
            }
        }
    }
}