#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLogin;
    private Panel pnlHero;
    private Label lblTitle;
    private Label lblLead;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnSignIn;
    private Label lblStatus;
    private Label lblHeroBadge;
    private Label lblHeroTitle;
    private Label lblHeroSubtitle;
    private Panel pnlFeature1;
    private Panel pnlFeature2;
    private Panel pnlFeature3;
    private Label lblFeature1;
    private Label lblFeature2;
    private Label lblFeature3;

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
        pnlLogin = new Panel();
        lblTitle = new Label();
        lblLead = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnSignIn = new Button();
        lblStatus = new Label();
        pnlHero = new Panel();
        lblHeroBadge = new Label();
        lblHeroTitle = new Label();
        lblHeroSubtitle = new Label();
        pnlFeature1 = new Panel();
        lblFeature1 = new Label();
        pnlFeature2 = new Panel();
        lblFeature2 = new Label();
        pnlFeature3 = new Panel();
        lblFeature3 = new Label();
        pnlLogin.SuspendLayout();
        pnlHero.SuspendLayout();
        pnlFeature1.SuspendLayout();
        pnlFeature2.SuspendLayout();
        pnlFeature3.SuspendLayout();
        SuspendLayout();
        pnlLogin.BackColor = Color.White;
        pnlLogin.Controls.Add(lblTitle);
        pnlLogin.Controls.Add(lblLead);
        pnlLogin.Controls.Add(lblEmail);
        pnlLogin.Controls.Add(txtEmail);
        pnlLogin.Controls.Add(lblPassword);
        pnlLogin.Controls.Add(txtPassword);
        pnlLogin.Controls.Add(btnSignIn);
        pnlLogin.Controls.Add(lblStatus);
        pnlLogin.Location = new Point(38, 38);
        pnlLogin.Name = "pnlLogin";
        pnlLogin.Size = new Size(392, 544);
        pnlLogin.TabIndex = 0;
        pnlLogin.Paint += PnlCard_Paint;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = AppTheme.Text;
        lblTitle.Location = new Point(34, 42);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(93, 50);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Войти";
        lblLead.ForeColor = AppTheme.MutedText;
        lblLead.Location = new Point(36, 104);
        lblLead.Name = "lblLead";
        lblLead.Size = new Size(315, 50);
        lblLead.TabIndex = 1;
        lblLead.Text = "Введите данные учетной записи, чтобы открыть курсы, задания и оценки.";
        lblEmail.AutoSize = true;
        lblEmail.ForeColor = AppTheme.MutedText;
        lblEmail.Location = new Point(38, 188);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(57, 23);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "E-mail";
        txtEmail.Location = new Point(38, 217);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "admin@study.local";
        txtEmail.Size = new Size(316, 30);
        txtEmail.TabIndex = 3;
        lblPassword.AutoSize = true;
        lblPassword.ForeColor = AppTheme.MutedText;
        lblPassword.Location = new Point(38, 279);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(67, 23);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "Пароль";
        txtPassword.Location = new Point(38, 308);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.PlaceholderText = "Введите пароль";
        txtPassword.Size = new Size(316, 30);
        txtPassword.TabIndex = 5;
        btnSignIn.Location = new Point(38, 388);
        btnSignIn.Name = "btnSignIn";
        btnSignIn.Size = new Size(316, 48);
        btnSignIn.TabIndex = 6;
        btnSignIn.Text = "Открыть систему";
        btnSignIn.UseVisualStyleBackColor = false;
        btnSignIn.Click += btnSignIn_Click;
        lblStatus.ForeColor = Color.FromArgb(178, 76, 76);
        lblStatus.Location = new Point(38, 454);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(316, 54);
        lblStatus.TabIndex = 7;
        pnlHero.BackColor = AppTheme.AccentDark;
        pnlHero.Controls.Add(lblHeroBadge);
        pnlHero.Controls.Add(lblHeroTitle);
        pnlHero.Controls.Add(lblHeroSubtitle);
        pnlHero.Controls.Add(pnlFeature1);
        pnlHero.Controls.Add(pnlFeature2);
        pnlHero.Controls.Add(pnlFeature3);
        pnlHero.Location = new Point(458, 0);
        pnlHero.Name = "pnlHero";
        pnlHero.Size = new Size(500, 620);
        pnlHero.TabIndex = 1;
        lblHeroBadge.BackColor = Color.FromArgb(55, 88, 128);
        lblHeroBadge.ForeColor = Color.FromArgb(225, 235, 245);
        lblHeroBadge.Location = new Point(44, 52);
        lblHeroBadge.Name = "lblHeroBadge";
        lblHeroBadge.Size = new Size(166, 31);
        lblHeroBadge.TabIndex = 0;
        lblHeroBadge.Text = "Учебная платформа";
        lblHeroBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblHeroTitle.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeroTitle.ForeColor = Color.White;
        lblHeroTitle.Location = new Point(43, 108);
        lblHeroTitle.Name = "lblHeroTitle";
        lblHeroTitle.Size = new Size(383, 132);
        lblHeroTitle.TabIndex = 1;
        lblHeroTitle.Text = "StudyPractice для практики и учебных курсов";
        lblHeroSubtitle.ForeColor = Color.FromArgb(217, 228, 239);
        lblHeroSubtitle.Location = new Point(47, 254);
        lblHeroSubtitle.Name = "lblHeroSubtitle";
        lblHeroSubtitle.Size = new Size(377, 67);
        lblHeroSubtitle.TabIndex = 2;
        lblHeroSubtitle.Text = "Преподаватели публикуют задания и проверяют работы, студенты отправляют решения и следят за успеваемостью.";
        pnlFeature1.BackColor = Color.FromArgb(43, 72, 109);
        pnlFeature1.Controls.Add(lblFeature1);
        pnlFeature1.Location = new Point(48, 357);
        pnlFeature1.Name = "pnlFeature1";
        pnlFeature1.Size = new Size(388, 58);
        pnlFeature1.TabIndex = 3;
        lblFeature1.ForeColor = Color.White;
        lblFeature1.Location = new Point(18, 18);
        lblFeature1.Name = "lblFeature1";
        lblFeature1.Size = new Size(341, 23);
        lblFeature1.TabIndex = 0;
        lblFeature1.Text = "Роли: студент, преподаватель, администратор";
        pnlFeature2.BackColor = Color.FromArgb(43, 72, 109);
        pnlFeature2.Controls.Add(lblFeature2);
        pnlFeature2.Location = new Point(48, 429);
        pnlFeature2.Name = "pnlFeature2";
        pnlFeature2.Size = new Size(388, 58);
        pnlFeature2.TabIndex = 4;
        lblFeature2.ForeColor = Color.White;
        lblFeature2.Location = new Point(18, 18);
        lblFeature2.Name = "lblFeature2";
        lblFeature2.Size = new Size(341, 23);
        lblFeature2.TabIndex = 0;
        lblFeature2.Text = "Задания, дедлайны и история отправок";
        pnlFeature3.BackColor = Color.FromArgb(43, 72, 109);
        pnlFeature3.Controls.Add(lblFeature3);
        pnlFeature3.Location = new Point(48, 501);
        pnlFeature3.Name = "pnlFeature3";
        pnlFeature3.Size = new Size(388, 58);
        pnlFeature3.TabIndex = 5;
        lblFeature3.ForeColor = Color.White;
        lblFeature3.Location = new Point(18, 18);
        lblFeature3.Name = "lblFeature3";
        lblFeature3.Size = new Size(341, 23);
        lblFeature3.TabIndex = 0;
        lblFeature3.Text = "Оценивание, комментарии и уведомления";
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(958, 620);
        Controls.Add(pnlHero);
        Controls.Add(pnlLogin);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        Text = "StudyPractice - Авторизация";
        pnlLogin.ResumeLayout(false);
        pnlLogin.PerformLayout();
        pnlHero.ResumeLayout(false);
        pnlFeature1.ResumeLayout(false);
        pnlFeature2.ResumeLayout(false);
        pnlFeature3.ResumeLayout(false);
        ResumeLayout(false);

        AppTheme.StylePrimaryButton(btnSignIn);
    }

    private void PnlCard_Paint(object sender, PaintEventArgs e)
    {
        var panel = (Panel)sender;
        AppTheme.ApplyCard(e, new Rectangle(0, 0, panel.Width - 1, panel.Height - 1));
    }
}
