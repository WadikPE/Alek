#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class AnalyticsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeader;
    private Label lblLead;
    private Panel pnlChart;
    private DataGridView gridSummary;
    private DataGridView gridDebt;
    private Label lblSummary;
    private Label lblDebts;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeader = new Label();
        lblLead = new Label();
        pnlChart = new Panel();
        gridSummary = new DataGridView();
        gridDebt = new DataGridView();
        lblSummary = new Label();
        lblDebts = new Label();
        ((System.ComponentModel.ISupportInitialize)gridSummary).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDebt).BeginInit();
        SuspendLayout();
        lblHeader.AutoSize = true;
        lblHeader.Font = AppTheme.HeaderFont;
        lblHeader.Location = new Point(24, 18);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(162, 41);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Аналитика";
        lblLead.AutoSize = true;
        lblLead.ForeColor = AppTheme.MutedText;
        lblLead.Location = new Point(28, 64);
        lblLead.Name = "lblLead";
        lblLead.Size = new Size(314, 23);
        lblLead.TabIndex = 1;
        lblLead.Text = "Сводка по результатам, рискам и прогрессу";
        pnlChart.BackColor = Color.White;
        pnlChart.Location = new Point(28, 108);
        pnlChart.Name = "pnlChart";
        pnlChart.Size = new Size(1188, 268);
        pnlChart.TabIndex = 2;
        pnlChart.Paint += pnlChart_Paint;
        lblSummary.AutoSize = true;
        lblSummary.Font = AppTheme.SectionFont;
        lblSummary.Location = new Point(28, 396);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(174, 25);
        lblSummary.TabIndex = 3;
        lblSummary.Text = "Сводка по результатам";
        gridSummary.Location = new Point(28, 432);
        gridSummary.Name = "gridSummary";
        gridSummary.Size = new Size(578, 282);
        gridSummary.TabIndex = 4;
        lblDebts.AutoSize = true;
        lblDebts.Font = AppTheme.SectionFont;
        lblDebts.Location = new Point(638, 396);
        lblDebts.Name = "lblDebts";
        lblDebts.Size = new Size(145, 25);
        lblDebts.TabIndex = 5;
        lblDebts.Text = "Риски и долги";
        gridDebt.Location = new Point(638, 432);
        gridDebt.Name = "gridDebt";
        gridDebt.Size = new Size(578, 282);
        gridDebt.TabIndex = 6;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1248, 748);
        Controls.Add(gridDebt);
        Controls.Add(lblDebts);
        Controls.Add(gridSummary);
        Controls.Add(lblSummary);
        Controls.Add(pnlChart);
        Controls.Add(lblLead);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AnalyticsForm";
        Text = "StudyPractice - Аналитика";
        ((System.ComponentModel.ISupportInitialize)gridSummary).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDebt).EndInit();
        ResumeLayout(false);
        PerformLayout();

        AppTheme.StyleGrid(gridSummary);
        AppTheme.StyleGrid(gridDebt);
    }
}
