using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class AnalyticsForm : Form
{
    private readonly UserSession _session;
    private List<AnalyticsRow> _averageRows = new();

    public AnalyticsForm(UserSession session)
    {
        _session = session;
        InitializeComponent();
        AppTheme.StyleForm(this);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadAnalyticsAsync();
    }

    private async Task LoadAnalyticsAsync()
    {
        _averageRows = await ServiceRegistry.Analytics.GetAverageScoresAsync(_session);
        var debts = await ServiceRegistry.Analytics.GetDebtsAsync(_session);

        gridSummary.DataSource = _averageRows;
        gridDebt.DataSource = debts;

        AppTheme.ConfigureGridHeaders(gridSummary, new Dictionary<string, string>
        {
            ["Name"] = "Показатель",
            ["Value"] = "Значение",
            ["Status"] = "Статус"
        });

        AppTheme.ConfigureGridHeaders(gridDebt, new Dictionary<string, string>
        {
            ["Name"] = "Показатель",
            ["Value"] = "Значение",
            ["Status"] = "Статус"
        });

        pnlChart.Invalidate();
    }

    private void pnlChart_Paint(object? sender, PaintEventArgs e)
    {
        AppTheme.ApplyCard(e, new Rectangle(0, 0, pnlChart.Width - 1, pnlChart.Height - 1));

        if (_averageRows.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "Пока нет данных для визуализации", Font, new Point(24, 24), AppTheme.MutedText);
            return;
        }

        var rows = _averageRows.Take(6).ToList();
        var maxValue = Math.Max(1M, rows.Max(item => item.Value));
        var drawingArea = new Rectangle(40, 40, pnlChart.Width - 90, pnlChart.Height - 85);
        var barSpacing = 18;
        var barWidth = Math.Max(40, (drawingArea.Width - barSpacing * (rows.Count - 1)) / rows.Count);

        using var axisPen = new Pen(Color.Gainsboro, 1.4f);
        using var barBrush = new SolidBrush(AppTheme.Accent);
        using var valueBrush = new SolidBrush(AppTheme.Text);
        using var mutedBrush = new SolidBrush(AppTheme.MutedText);
        using var captionFont = new Font("Segoe UI", 9F);
        using var valueFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

        e.Graphics.DrawLine(axisPen, drawingArea.Left, drawingArea.Bottom, drawingArea.Right, drawingArea.Bottom);

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var ratio = (float)(row.Value / maxValue);
            var height = Math.Max(12, (int)(drawingArea.Height * ratio));
            var x = drawingArea.Left + index * (barWidth + barSpacing);
            var y = drawingArea.Bottom - height;
            var barRectangle = new Rectangle(x, y, barWidth, height);

            e.Graphics.FillRectangle(barBrush, barRectangle);
            e.Graphics.DrawString(row.Value.ToString("0.#"), valueFont, valueBrush, x, y - 22);

            var label = row.Name.Length > 16 ? row.Name[..16] + "..." : row.Name;
            e.Graphics.DrawString(label, captionFont, mutedBrush, new RectangleF(x, drawingArea.Bottom + 8, barWidth + 24, 36));
        }
    }
}
