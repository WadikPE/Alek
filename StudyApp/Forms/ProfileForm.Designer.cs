#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class ProfileForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeader;
    private Panel pnlProfile;
    private Label lblNameCaption;
    private Label lblNameValue;
    private Label lblEmailCaption;
    private Label lblEmailValue;
    private Label lblRoleCaption;
    private Label lblRoleValue;
    private Label lblGroupCaption;
    private Label lblGroupValue;
    private DataGridView gridNotifications;
    private Button btnMarkRead;
    private Label lblNotifications;
    private Label lblLead;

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
        pnlProfile = new Panel();
        lblNameCaption = new Label();
        lblNameValue = new Label();
        lblEmailCaption = new Label();
        lblEmailValue = new Label();
        lblRoleCaption = new Label();
        lblRoleValue = new Label();
        lblGroupCaption = new Label();
        lblGroupValue = new Label();
        lblNotifications = new Label();
        gridNotifications = new DataGridView();
        btnMarkRead = new Button();
        pnlProfile.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridNotifications).BeginInit();
        SuspendLayout();
        lblHeader.AutoSize = true;
        lblHeader.Font = AppTheme.HeaderFont;
        lblHeader.Location = new Point(24, 18);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(143, 41);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Профиль";
        lblLead.AutoSize = true;
        lblLead.ForeColor = AppTheme.MutedText;
        lblLead.Location = new Point(28, 64);
        lblLead.Name = "lblLead";
        lblLead.Size = new Size(277, 23);
        lblLead.TabIndex = 1;
        lblLead.Text = "Информация о пользователе и уведомления";
        pnlProfile.BackColor = Color.White;
        pnlProfile.Controls.Add(lblNameCaption);
        pnlProfile.Controls.Add(lblNameValue);
        pnlProfile.Controls.Add(lblEmailCaption);
        pnlProfile.Controls.Add(lblEmailValue);
        pnlProfile.Controls.Add(lblRoleCaption);
        pnlProfile.Controls.Add(lblRoleValue);
        pnlProfile.Controls.Add(lblGroupCaption);
        pnlProfile.Controls.Add(lblGroupValue);
        pnlProfile.Location = new Point(28, 108);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.Size = new Size(430, 286);
        pnlProfile.TabIndex = 2;
        pnlProfile.Paint += Card_Paint;
        lblNameCaption.AutoSize = true;
        lblNameCaption.ForeColor = AppTheme.MutedText;
        lblNameCaption.Location = new Point(24, 24);
        lblNameCaption.Name = "lblNameCaption";
        lblNameCaption.Size = new Size(51, 23);
        lblNameCaption.TabIndex = 0;
        lblNameCaption.Text = "ФИО";
        lblNameValue.AutoSize = true;
        lblNameValue.Font = AppTheme.SectionFont;
        lblNameValue.Location = new Point(24, 48);
        lblNameValue.Name = "lblNameValue";
        lblNameValue.Size = new Size(20, 25);
        lblNameValue.TabIndex = 1;
        lblNameValue.Text = "-";
        lblEmailCaption.AutoSize = true;
        lblEmailCaption.ForeColor = AppTheme.MutedText;
        lblEmailCaption.Location = new Point(24, 96);
        lblEmailCaption.Name = "lblEmailCaption";
        lblEmailCaption.Size = new Size(57, 23);
        lblEmailCaption.TabIndex = 2;
        lblEmailCaption.Text = "E-mail";
        lblEmailValue.AutoSize = true;
        lblEmailValue.Font = AppTheme.SectionFont;
        lblEmailValue.Location = new Point(24, 120);
        lblEmailValue.Name = "lblEmailValue";
        lblEmailValue.Size = new Size(20, 25);
        lblEmailValue.TabIndex = 3;
        lblEmailValue.Text = "-";
        lblRoleCaption.AutoSize = true;
        lblRoleCaption.ForeColor = AppTheme.MutedText;
        lblRoleCaption.Location = new Point(24, 170);
        lblRoleCaption.Name = "lblRoleCaption";
        lblRoleCaption.Size = new Size(47, 23);
        lblRoleCaption.TabIndex = 4;
        lblRoleCaption.Text = "Роль";
        lblRoleValue.AutoSize = true;
        lblRoleValue.Font = AppTheme.SectionFont;
        lblRoleValue.Location = new Point(24, 194);
        lblRoleValue.Name = "lblRoleValue";
        lblRoleValue.Size = new Size(20, 25);
        lblRoleValue.TabIndex = 5;
        lblRoleValue.Text = "-";
        lblGroupCaption.AutoSize = true;
        lblGroupCaption.ForeColor = AppTheme.MutedText;
        lblGroupCaption.Location = new Point(194, 170);
        lblGroupCaption.Name = "lblGroupCaption";
        lblGroupCaption.Size = new Size(69, 23);
        lblGroupCaption.TabIndex = 6;
        lblGroupCaption.Text = "Группа";
        lblGroupValue.AutoSize = true;
        lblGroupValue.Font = AppTheme.SectionFont;
        lblGroupValue.Location = new Point(194, 194);
        lblGroupValue.Name = "lblGroupValue";
        lblGroupValue.Size = new Size(20, 25);
        lblGroupValue.TabIndex = 7;
        lblGroupValue.Text = "-";
        lblNotifications.AutoSize = true;
        lblNotifications.Font = AppTheme.SectionFont;
        lblNotifications.Location = new Point(486, 108);
        lblNotifications.Name = "lblNotifications";
        lblNotifications.Size = new Size(130, 25);
        lblNotifications.TabIndex = 3;
        lblNotifications.Text = "Уведомления";
        gridNotifications.Location = new Point(486, 145);
        gridNotifications.Name = "gridNotifications";
        gridNotifications.Size = new Size(674, 428);
        gridNotifications.TabIndex = 4;
        btnMarkRead.Location = new Point(959, 590);
        btnMarkRead.Name = "btnMarkRead";
        btnMarkRead.Size = new Size(201, 46);
        btnMarkRead.TabIndex = 5;
        btnMarkRead.Text = "Отметить прочитанным";
        btnMarkRead.UseVisualStyleBackColor = false;
        btnMarkRead.Click += btnMarkRead_Click;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1192, 660);
        Controls.Add(btnMarkRead);
        Controls.Add(gridNotifications);
        Controls.Add(lblNotifications);
        Controls.Add(pnlProfile);
        Controls.Add(lblLead);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProfileForm";
        Text = "StudyPractice - Профиль";
        pnlProfile.ResumeLayout(false);
        pnlProfile.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridNotifications).EndInit();
        ResumeLayout(false);
        PerformLayout();

        AppTheme.StyleGrid(gridNotifications);
        AppTheme.StylePrimaryButton(btnMarkRead);
    }

    private void Card_Paint(object sender, PaintEventArgs e)
    {
        var panel = (Panel)sender;
        AppTheme.ApplyCard(e, new Rectangle(0, 0, panel.Width - 1, panel.Height - 1));
    }
}
