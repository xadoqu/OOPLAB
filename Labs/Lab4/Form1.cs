using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Form1 : Form
    {
        public static readonly MyEditor Editor = new MyEditor();

        private ToolStripMenuItem menuObjPoint = null!;
        private ToolStripMenuItem menuObjLine = null!;
        private ToolStripMenuItem menuObjRect = null!;
        private ToolStripMenuItem menuObjEllipse = null!;
        private ToolStripMenuItem menuObjLineOO = null!;
        private ToolStripMenuItem menuObjCube = null!;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            BuildInterface();
            SelectShape(() => new LineShape(), menuObjLine);
        }

        private void BuildInterface()
        {
            this.Text = "Графічний редактор Lab4";
            this.Width = 850;
            this.Height = 620;

            MenuStrip mainMenu = new MenuStrip();

            ToolStripMenuItem menuFile = new ToolStripMenuItem("Файл");
            ToolStripMenuItem menuFileExit = new ToolStripMenuItem("Вихід", null, (s, e) => Application.Exit());
            menuFile.DropDownItems.Add(menuFileExit);

            ToolStripMenuItem menuObjects = new ToolStripMenuItem("Об’єкти");
            menuObjPoint = new ToolStripMenuItem("Крапка", null, (s, e) => SelectShape(() => new PointShape(), menuObjPoint));
            menuObjLine = new ToolStripMenuItem("Лінія", null, (s, e) => SelectShape(() => new LineShape(), menuObjLine));
            menuObjRect = new ToolStripMenuItem("Прямокутник", null, (s, e) => SelectShape(() => new RectShape(), menuObjRect));
            menuObjEllipse = new ToolStripMenuItem("Еліпс", null, (s, e) => SelectShape(() => new EllipseShape(), menuObjEllipse));
            menuObjLineOO = new ToolStripMenuItem("Лінія з кружечками", null, (s, e) => SelectShape(() => new LineOOShape(), menuObjLineOO));
            menuObjCube = new ToolStripMenuItem("Каркас куба", null, (s, e) => SelectShape(() => new CubeShape(), menuObjCube));

            menuObjects.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuObjPoint, menuObjLine, menuObjRect, menuObjEllipse, menuObjLineOO, menuObjCube
            });

            ToolStripMenuItem menuHelp = new ToolStripMenuItem("Довідка");
            ToolStripMenuItem menuHelpAbout = new ToolStripMenuItem("Про програму", null, (s, e) =>
                MessageBox.Show("Лабораторна робота №4", "Про програму"));
            menuHelp.DropDownItems.Add(menuHelpAbout);

            mainMenu.Items.Add(menuFile);
            mainMenu.Items.Add(menuObjects);
            mainMenu.Items.Add(menuHelp);
            this.MainMenuStrip = mainMenu;

            ImageList imageList = new ImageList { ImageSize = new Size(16, 16) };

            Bitmap bmpPoint = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpPoint))
            {
                g.FillRectangle(Brushes.Black, 7, 7, 3, 3);
            }

            Bitmap bmpLine = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpLine))
            {
                g.DrawLine(Pens.Black, 2, 13, 13, 2);
            }

            Bitmap bmpRect = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpRect))
            {
                g.DrawRectangle(Pens.Black, 2, 2, 11, 11);
            }

            Bitmap bmpEllipse = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpEllipse))
            {
                g.FillEllipse(Brushes.Pink, 2, 2, 11, 11);
                g.DrawEllipse(Pens.Black, 2, 2, 11, 11);
            }

            Bitmap bmpLineOO = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpLineOO))
            {
                g.DrawLine(Pens.Black, 3, 12, 12, 3);
                g.FillEllipse(Brushes.Pink, 1, 10, 5, 5);
                g.DrawEllipse(Pens.Black, 1, 10, 5, 5);
                g.FillEllipse(Brushes.Pink, 10, 1, 5, 5);
                g.DrawEllipse(Pens.Black, 10, 1, 5, 5);
            }

            Bitmap bmpCube = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmpCube))
            {
                g.DrawRectangle(Pens.Black, 2, 5, 8, 8);
                g.DrawRectangle(Pens.Black, 6, 2, 8, 8);
                g.DrawLine(Pens.Black, 2, 5, 6, 2);
                g.DrawLine(Pens.Black, 10, 5, 14, 2);
                g.DrawLine(Pens.Black, 2, 13, 6, 10);
                g.DrawLine(Pens.Black, 10, 13, 14, 10);
            }

            imageList.Images.AddRange(new Image[] { bmpPoint, bmpLine, bmpRect, bmpEllipse, bmpLineOO, bmpCube });

            ToolStrip toolStrip = new ToolStrip { ImageList = imageList };

            toolStrip.Items.Add(CreateToolButton(0, "Крапка", () => SelectShape(() => new PointShape(), menuObjPoint)));
            toolStrip.Items.Add(CreateToolButton(1, "Лінія", () => SelectShape(() => new LineShape(), menuObjLine)));
            toolStrip.Items.Add(CreateToolButton(2, "Прямокутник", () => SelectShape(() => new RectShape(), menuObjRect)));
            toolStrip.Items.Add(CreateToolButton(3, "Еліпс", () => SelectShape(() => new EllipseShape(), menuObjEllipse)));
            toolStrip.Items.Add(CreateToolButton(4, "Лінія з кружечками", () => SelectShape(() => new LineOOShape(), menuObjLineOO)));
            toolStrip.Items.Add(CreateToolButton(5, "Каркас куба", () => SelectShape(() => new CubeShape(), menuObjCube)));

            this.Controls.Add(toolStrip);
            this.Controls.Add(mainMenu);

            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) Editor.OnLBdown(e.X, e.Y); };
            this.MouseMove += (s, e) => Editor.OnMouseMove(e.X, e.Y, this);
            this.MouseUp += (s, e) => { if (e.Button == MouseButtons.Left) Editor.OnLBup(e.X, e.Y, this); };
        }

        private ToolStripButton CreateToolButton(int imageIndex, string tooltip, Action onClick)
        {
            ToolStripButton btn = new ToolStripButton
            {
                ImageIndex = imageIndex,
                DisplayStyle = ToolStripItemDisplayStyle.Image,
                ToolTipText = tooltip
            };
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void SelectShape(Func<Shape> factory, ToolStripMenuItem activeItem)
        {
            Editor.Start(factory);

            menuObjPoint.Checked = false;
            menuObjLine.Checked = false;
            menuObjRect.Checked = false;
            menuObjEllipse.Checked = false;
            menuObjLineOO.Checked = false;
            menuObjCube.Checked = false;

            activeItem.Checked = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Editor.OnPaint(e.Graphics);
        }
    }
}