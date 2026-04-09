namespace StudyApp.UI;

public static class AppTheme
{
    public static readonly Color Background = Color.FromArgb(243, 247, 251);
    public static readonly Color Surface = Color.White;
    public static readonly Color Accent = Color.FromArgb(36, 96, 150);
    public static readonly Color AccentDark = Color.FromArgb(31, 56, 88);
    public static readonly Color AccentSoft = Color.FromArgb(231, 239, 247);
    public static readonly Color InputFill = Color.FromArgb(250, 252, 255);
    public static readonly Color InputBorder = Color.FromArgb(188, 204, 220);
    public static readonly Color Success = Color.FromArgb(52, 128, 98);
    public static readonly Color Border = Color.FromArgb(218, 227, 236);
    public static readonly Color MutedText = Color.FromArgb(98, 112, 126);
    public static readonly Color Text = Color.FromArgb(34, 43, 54);
    public static readonly Font HeaderFont = new("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font SectionFont = new("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font CaptionFont = new("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

    public static void StyleForm(Form form)
    {
        form.BackColor = Background;
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        form.StartPosition = FormStartPosition.CenterScreen;
    }

    public static void StylePrimaryButton(Button button)
    {
        button.BackColor = Accent;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
    }

    public static void StyleGhostButton(Button button)
    {
        button.BackColor = AccentSoft;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = InputBorder;
        button.ForeColor = Accent;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
    }

    public static void StyleTextBox(TextBox textBox)
    {
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.BackColor = InputFill;
        textBox.ForeColor = Text;
        textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.BackColor = InputFill;
        comboBox.ForeColor = Text;
        comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleDateTimePicker(DateTimePicker picker)
    {
        picker.CalendarForeColor = Text;
        picker.CalendarMonthBackground = Color.White;
        picker.CalendarTitleBackColor = Accent;
        picker.CalendarTitleForeColor = Color.White;
        picker.CalendarTrailingForeColor = MutedText;
        picker.BackColor = InputFill;
        picker.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleNumeric(NumericUpDown numeric)
    {
        numeric.BorderStyle = BorderStyle.FixedSingle;
        numeric.BackColor = InputFill;
        numeric.ForeColor = Text;
        numeric.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToResizeColumns = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Accent;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Accent;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeight = 42;
        grid.DefaultCellStyle.SelectionBackColor = AccentSoft;
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        grid.DefaultCellStyle.Padding = new Padding(5, 4, 5, 4);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.RowsDefaultCellStyle.BackColor = Surface;
        grid.RowsDefaultCellStyle.ForeColor = Text;
        grid.RowsDefaultCellStyle.SelectionBackColor = AccentSoft;
        grid.RowsDefaultCellStyle.SelectionForeColor = Text;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = AccentSoft;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Text;
        grid.RowTemplate.Height = 34;
        grid.ReadOnly = true;
        grid.ScrollBars = ScrollBars.Vertical;
        grid.Refresh();
    }

    public static void ConfigureGridHeaders(DataGridView grid, Dictionary<string, string> headers, params string[] hiddenColumns)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (headers.TryGetValue(column.DataPropertyName, out var header) || headers.TryGetValue(column.Name, out header))
            {
                column.HeaderText = header;
            }

            column.Visible = !hiddenColumns.Contains(column.DataPropertyName) && !hiddenColumns.Contains(column.Name);
            column.AutoSizeMode = column.Visible ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.NotSet;
            column.MinimumWidth = column.Visible ? 90 : 2;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    public static void ConfigureGridFillWeights(DataGridView grid, Dictionary<string, float> weights)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (!column.Visible)
            {
                continue;
            }

            if (weights.TryGetValue(column.DataPropertyName, out var weight) || weights.TryGetValue(column.Name, out weight))
            {
                column.FillWeight = weight;
            }
        }
    }

    public static void ApplyCard(PaintEventArgs e, Rectangle bounds)
    {
        var cardBounds = new Rectangle(bounds.X + 1, bounds.Y + 1, bounds.Width - 3, bounds.Height - 3);
        var shadowBounds = new Rectangle(cardBounds.X + 2, cardBounds.Y + 3, cardBounds.Width, cardBounds.Height);
        using var shadowBrush = new SolidBrush(Color.FromArgb(18, 18, 38, 63));
        using var backgroundBrush = new SolidBrush(Surface);
        using var borderPen = new Pen(Border);
        e.Graphics.FillRectangle(shadowBrush, shadowBounds);
        e.Graphics.FillRectangle(backgroundBrush, cardBounds);
        e.Graphics.DrawRectangle(borderPen, cardBounds);
    }
}
