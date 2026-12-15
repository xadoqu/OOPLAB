using RGR;
using System;
using System.IO;
using System.Windows.Forms;

namespace RGR
{
    public partial class MainForm : Form
    {
        private readonly TableViewClass _tableView;
        private readonly DataGridView _dataGridView;

        public MainForm()
        {
            Text = "Таблиця";
            Width = 950;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");

            ToolStripMenuItem openItem = new ToolStripMenuItem("Відкрити...", null, OpenMenuItem_Click);
            ToolStripMenuItem saveItem = new ToolStripMenuItem("Запистаи", null, SaveMenuItem_Click);
            ToolStripMenuItem saveAsItem = new ToolStripMenuItem("Записати як...", null, SaveAsMenuItem_Click);

            fileMenu.DropDownItems.Add(openItem);
            fileMenu.DropDownItems.Add(saveItem);
            fileMenu.DropDownItems.Add(saveAsItem);
            menuStrip.Items.Add(fileMenu);

            _dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill
            };

            Controls.Add(_dataGridView);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;

            _tableView = new TableViewClass(_dataGridView);
        }

        private void OpenMenuItem_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Відкрити таблицю"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                _tableView.OpenTable(openDialog.FileName);
                Text = $"Таблиця - {openDialog.FileName}";
            }
        }

        private void SaveMenuItem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_tableView.CurrentFilePath))
            {
                SaveAsMenuItem_Click(sender, e);
                return;
            }

            _tableView.SaveTable();
            MessageBox.Show("Файл успішно збережено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveAsMenuItem_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Записати таблицю як..."
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                _tableView.SaveTableAs(saveDialog.FileName);
                Text = $"Таблиця - {saveDialog.FileName}";
            }
        }
    }
}