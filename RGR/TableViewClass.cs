using RGR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RGR
{
    public enum SortDirectionState
    {
        None,
        Ascending,
        Descending
    }

    public class TableViewClass
    {
        private readonly DataGridView _grid;
        private readonly TableData _data;
        private int _lastSortedColumnIndex = -1;
        private SortDirectionState _sortState = SortDirectionState.None;

        public string CurrentFilePath { get; private set; } = string.Empty;

        public TableViewClass(DataGridView grid)
        {
            _grid = grid;
            _data = new TableData();
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
            _grid.CellValueChanged += Grid_CellValueChanged;
        }

        public void OpenTable(string filePath)
        {
            CurrentFilePath = filePath;
            _data.LoadFromFile(filePath);
            _lastSortedColumnIndex = -1;
            _sortState = SortDirectionState.None;
            RenderTable();
        }

        public void SaveTable()
        {
            if (!string.IsNullOrEmpty(CurrentFilePath))
            {
                SyncGridToData();
                _data.SaveToFile(CurrentFilePath);
            }
        }

        public void SaveTableAs(string filePath)
        {
            CurrentFilePath = filePath;
            SaveTable();
        }

        private void RenderTable()
        {
            _grid.Columns.Clear();
            _grid.Rows.Clear();

            if (_data.Headers.Count == 0) return;

            var numCol = new DataGridViewTextBoxColumn
            {
                Name = "RowNumber",
                HeaderText = "№",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            _grid.Columns.Add(numCol);

            for (int i = 0; i < _data.Headers.Count; i++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = $"Col_{i}",
                    HeaderText = _data.Headers[i],
                    SortMode = DataGridViewColumnSortMode.Programmatic
                };
                _grid.Columns.Add(col);
            }

            foreach (var row in _data.CurrentRows)
            {
                _grid.Rows.Add(row.ToArray());
            }

            UpdateHeaderGlyphs();
        }

        private void SyncGridToData()
        {
            for (int r = 0; r < _grid.Rows.Count; r++)
            {
                for (int c = 0; c < _grid.Columns.Count; c++)
                {
                    _data.CurrentRows[r][c] = _grid.Rows[r].Cells[c].Value?.ToString() ?? string.Empty;
                }
            }
        }

        private void Grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                string newValue = _grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? string.Empty;
                string rowId = _grid.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? string.Empty;

                _data.CurrentRows[e.RowIndex][e.ColumnIndex] = newValue;

                var origRow = _data.OriginalRows.FirstOrDefault(r => r[0] == rowId);
                if (origRow != null)
                {
                    origRow[e.ColumnIndex] = newValue;
                }
            }
        }

        private void Grid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || _data.CurrentRows.Count == 0)
                return;

            int colIndex = e.ColumnIndex;

            if (_lastSortedColumnIndex != colIndex)
            {
                _lastSortedColumnIndex = colIndex;
                _sortState = SortDirectionState.Ascending;
            }
            else
            {
                _sortState = _sortState switch
                {
                    SortDirectionState.Ascending => SortDirectionState.Descending,
                    SortDirectionState.Descending => SortDirectionState.None,
                    _ => SortDirectionState.Ascending
                };
            }

            ApplySort(colIndex);
            RenderTable();
        }

        private void ApplySort(int colIndex)
        {
            if (_sortState == SortDirectionState.None)
            {
                _data.ResetSort();
                return;
            }

            if (colIndex == 0)
            {
                _data.CurrentRows = _sortState == SortDirectionState.Ascending
                    ? _data.CurrentRows.OrderBy(r => int.Parse(r[0])).ToList()
                    : _data.CurrentRows.OrderByDescending(r => int.Parse(r[0])).ToList();
            }
            else
            {
                _data.CurrentRows = _sortState == SortDirectionState.Ascending
                    ? _data.CurrentRows.OrderBy(r => r[colIndex], StringComparer.CurrentCultureIgnoreCase).ToList()
                    : _data.CurrentRows.OrderByDescending(r => r[colIndex], StringComparer.CurrentCultureIgnoreCase).ToList();
            }
        }

        private void UpdateHeaderGlyphs()
        {
            for (int i = 0; i < _grid.Columns.Count; i++)
            {
                string baseTitle = i == 0 ? "№" : _data.Headers[i - 1];
                if (i == _lastSortedColumnIndex)
                {
                    _grid.Columns[i].HeaderText = _sortState switch
                    {
                        SortDirectionState.Ascending => $"{baseTitle} ▲",
                        SortDirectionState.Descending => $"{baseTitle} ▼",
                        _ => baseTitle
                    };
                }
                else
                {
                    _grid.Columns[i].HeaderText = baseTitle;
                }
            }
        }
    }
}