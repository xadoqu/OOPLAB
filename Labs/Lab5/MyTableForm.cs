using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab5
{
    public class MyTableForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Button btnDelete = new Button();

        public event Action<int>? RowSelected;
        public event Action<int>? RowDeleteRequested;

        public MyTableForm()
        {
            this.Text = "Таблиця об’єктів";
            this.Size = new Size(460, 360);
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;

            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.Columns.Add("colName", "Назва");
            grid.Columns.Add("colX1", "x1");
            grid.Columns.Add("colY1", "y1");
            grid.Columns.Add("colX2", "x2");
            grid.Columns.Add("colY2", "y2");

            grid.SelectionChanged += (s, e) =>
            {
                if (grid.SelectedRows.Count > 0)
                    RowSelected?.Invoke(grid.SelectedRows[0].Index);
                else
                    RowSelected?.Invoke(-1);
            };

            grid.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete && grid.SelectedRows.Count > 0)
                {
                    RowDeleteRequested?.Invoke(grid.SelectedRows[0].Index);
                }
            };

            btnDelete.Text = "Видалити вибраний об’єкт";
            btnDelete.Dock = DockStyle.Bottom;
            btnDelete.Height = 32;
            btnDelete.Click += (s, e) =>
            {
                if (grid.SelectedRows.Count > 0)
                {
                    RowDeleteRequested?.Invoke(grid.SelectedRows[0].Index);
                }
            };

            this.Controls.Add(grid);
            this.Controls.Add(btnDelete);
        }

        public void AddRow(string name, int x1, int y1, int x2, int y2)
        {
            grid.Rows.Add(name, x1, y1, x2, y2);
        }

        public void ClearRows()
        {
            grid.Rows.Clear();
        }

        public void RemoveRow(int index)
        {
            if (index >= 0 && index < grid.Rows.Count)
            {
                grid.Rows.RemoveAt(index);
            }
        }
    }
}