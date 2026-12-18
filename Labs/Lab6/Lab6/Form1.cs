using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Lab6Ipc;

namespace Lab6
{
    public partial class Form1 : Form
    {
        private readonly Label lblLog = new Label();

        public Form1()
        {
            InitializeComponent();
            this.Text = "Lab6";
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(20, 20);
            this.Size = new Size(520, 140);

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem menuWork = new ToolStripMenuItem("Робота");
            ToolStripMenuItem menuRun = new ToolStripMenuItem("Запустити генерацію та графік...", null, (s, e) => RunScenario());
            ToolStripMenuItem menuExit = new ToolStripMenuItem("Вихід", null, (s, e) => Close());
            menuWork.DropDownItems.AddRange(new ToolStripItem[] { menuRun, new ToolStripSeparator(), menuExit });
            menu.Items.Add(menuWork);
            this.MainMenuStrip = menu;

            lblLog.Dock = DockStyle.Fill;
            lblLog.TextAlign = ContentAlignment.MiddleLeft;
            lblLog.Padding = new Padding(10, 0, 0, 0);
            lblLog.Text = "Оберіть меню «Робота» -> «Запустити генерацію та графік...»";

            this.Controls.Add(lblLog);
            this.Controls.Add(menu);

            this.FormClosing += (s, e) => CloseChildApps();
        }

        private void RunScenario()
        {
            using (ParamsDialog dlg = new ParamsDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                IntPtr hwndObj2 = EnsureAppRunning("Object2");
                IntPtr hwndObj3 = EnsureAppRunning("Object3");

                if (hwndObj2 == IntPtr.Zero || hwndObj3 == IntPtr.Zero)
                {
                    MessageBox.Show("Не вдалося знайти або запустити Object2.exe / Object3.exe!", "Помилка");
                    return;
                }

                string payload = string.Format(CultureInfo.InvariantCulture, "{0};{1};{2}", dlg.N, dlg.Min, dlg.Max);
                lblLog.Text = $"Надсилання параметрів ({payload}) у Object2...";
                IpcHelper.SendString(hwndObj2, payload);
            }
        }

        private IntPtr EnsureAppRunning(string appName)
        {
            IntPtr hwnd = IpcHelper.FindWindow(null, appName);
            if (hwnd != IntPtr.Zero) return hwnd;

            string exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{appName}.exe");
            if (!File.Exists(exePath)) return IntPtr.Zero;

            Process.Start(exePath);

            for (int i = 0; i < 40; i++)
            {
                Thread.Sleep(100);
                hwnd = IpcHelper.FindWindow(null, appName);
                if (hwnd != IntPtr.Zero) break;
            }
            return hwnd;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == IpcHelper.MSG_OBJ2_DONE)
            {
                lblLog.Text = "Object2 завершив. Надсилання команди в Object3...";
                IntPtr hwndObj3 = IpcHelper.FindWindow(null, "Object3");
                if (hwndObj3 != IntPtr.Zero)
                {
                    IpcHelper.PostMessage(hwndObj3, IpcHelper.MSG_OBJ3_START, IntPtr.Zero, IntPtr.Zero);
                }
            }
            else if (m.Msg == IpcHelper.MSG_OBJ3_DONE)
            {
                lblLog.Text = "Готово! Результати відображено в Object2 та Object3.";
                IpcHelper.SetForegroundWindow(this.Handle);
            }

            base.WndProc(ref m);
        }

        private void CloseChildApps()
        {
            IntPtr hwndObj2 = IpcHelper.FindWindow(null, "Object2");
            if (hwndObj2 != IntPtr.Zero)
                IpcHelper.PostMessage(hwndObj2, IpcHelper.MSG_CLOSE_ALL, IntPtr.Zero, IntPtr.Zero);

            IntPtr hwndObj3 = IpcHelper.FindWindow(null, "Object3");
            if (hwndObj3 != IntPtr.Zero)
                IpcHelper.PostMessage(hwndObj3, IpcHelper.MSG_CLOSE_ALL, IntPtr.Zero, IntPtr.Zero);
        }
    }

    public class ParamsDialog : Form
    {
        private readonly NumericUpDown numN = new NumericUpDown { Minimum = 2, Maximum = 100, Value = 15 };
        private readonly TextBox txtMin = new TextBox { Text = "-10" };
        private readonly TextBox txtMax = new TextBox { Text = "10" };

        public int N => (int)numN.Value;
        public double Min => double.TryParse(txtMin.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v) ? v : -10;
        public double Max => double.TryParse(txtMax.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v) ? v : 10;

        public ParamsDialog()
        {
            this.Text = "Параметри генерації";
            this.Size = new Size(280, 190);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label l1 = new Label { Text = "n:", Left = 15, Top = 18, Width = 60 };
            numN.SetBounds(90, 15, 150, 25);

            Label l2 = new Label { Text = "Min:", Left = 15, Top = 53, Width = 60 };
            txtMin.SetBounds(90, 50, 150, 25);

            Label l3 = new Label { Text = "Max:", Left = 15, Top = 88, Width = 60 };
            txtMax.SetBounds(90, 85, 150, 25);

            Button btnOk = new Button { Text = "Виконати", DialogResult = DialogResult.OK, Left = 60, Top = 120, Width = 85 };
            Button btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel, Left = 155, Top = 120, Width = 85 };

            this.Controls.AddRange(new Control[] { l1, numN, l2, txtMin, l3, txtMax, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}