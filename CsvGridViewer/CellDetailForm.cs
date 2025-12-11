using System.Windows.Forms;

namespace CsvGridViewer
{
    public class CellDetailForm : Form
    {
        private readonly TextBox _textBox;
        private readonly Button _btnClose;

        public CellDetailForm(string cellValue)
        {
            Text = "Cell Value";
            Width = 400;
            Height = 200;
            StartPosition = FormStartPosition.CenterParent;

            _textBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                Text = cellValue ?? string.Empty,
                ScrollBars = ScrollBars.Vertical
            };

            _btnClose = new Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom,
                Height = 35
            };
            _btnClose.Click += (s, e) => Close();

            Controls.Add(_textBox);
            Controls.Add(_btnClose);
        }
    }
}