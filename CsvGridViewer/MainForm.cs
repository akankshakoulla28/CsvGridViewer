using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CsvGridViewer
{
    public class MainForm : Form
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnLoadCsv = new Button();
        private readonly StatusStrip _statusStrip = new StatusStrip();
        private readonly ToolStripStatusLabel _statusLabel = new ToolStripStatusLabel("Ready");

        public MainForm()
        {
            Text = "CSV Grid Viewer";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            // ---------- GRID ----------
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // IMPORTANT: wire the double-click event
            _grid.CellDoubleClick += Grid_CellDoubleClick;

            // ---------- BUTTON ----------
            _btnLoadCsv.Text = "Load CSV";
            _btnLoadCsv.Dock = DockStyle.Top;
            _btnLoadCsv.Height = 40;
            _btnLoadCsv.Click += BtnLoadCsv_Click;

            // ---------- STATUS STRIP ----------
            _statusStrip.Items.Add(_statusLabel);

            // ---------- LAYOUT ----------
            Controls.Add(_grid);
            Controls.Add(_btnLoadCsv);
            Controls.Add(_statusStrip);
        }

        private void BtnLoadCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    dialog.Title = "Select CSV File";

                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        var table = LoadCsvIntoDataTable(dialog.FileName);
                        _grid.DataSource = table;
                        _statusLabel.Text = $"Loaded: {Path.GetFileName(dialog.FileName)}";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowError("An error occurred while loading the CSV file.");
            }
        }

        // 📌 This is what opens the popup
        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Ignore header clicks
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                var cell = _grid[e.ColumnIndex, e.RowIndex];
                var value = cell?.Value?.ToString() ?? string.Empty;

                using (var detailForm = new CellDetailForm(value))
                {
                    detailForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowError("An error occurred while opening the cell details.");
            }
        }

        private static DataTable LoadCsvIntoDataTable(string filePath)
        {
            var table = new DataTable("CsvData");
            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                return table;

            var firstLineValues = SplitCsvLine(lines[0]);
            for (int i = 0; i < firstLineValues.Length; i++)
            {
                table.Columns.Add($"C{i + 1}");
            }

            foreach (var line in lines)
            {
                var values = SplitCsvLine(line);
                var rowValues = new object[table.Columns.Count];

                for (int i = 0; i < table.Columns.Count; i++)
                {
                    rowValues[i] = i < values.Length ? values[i] : string.Empty;
                }

                table.Rows.Add(rowValues);
            }

            return table;
        }

        private static string[] SplitCsvLine(string line)
        {
            return (line ?? string.Empty)
                .Split(',')
                .Select(v => v.Trim())
                .ToArray();
        }

        private void ShowError(string message)
        {
            _statusLabel.Text = message;
            MessageBox.Show(this, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}