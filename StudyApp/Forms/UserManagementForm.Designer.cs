#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class UserManagementForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeader;
    private Label lblLead;
    private DataGridView gridUsers;
    private Button btnAddUser;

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
        gridUsers = new DataGridView();
        btnAddUser = new Button();
        ((System.ComponentModel.ISupportInitialize)gridUsers).BeginInit();
        SuspendLayout();
        lblHeader.AutoSize = true;
        lblHeader.Font = AppTheme.HeaderFont;
        lblHeader.Location = new Point(26, 20);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(154, 41);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Пользователи";
        lblLead.AutoSize = true;
        lblLead.ForeColor = AppTheme.MutedText;
        lblLead.Location = new Point(29, 67);
        lblLead.Name = "lblLead";
        lblLead.Size = new Size(333, 23);
        lblLead.TabIndex = 1;
        lblLead.Text = "Добавление и просмотр учетных записей системы";
        gridUsers.Location = new Point(30, 110);
        gridUsers.Name = "gridUsers";
        gridUsers.Size = new Size(900, 378);
        gridUsers.TabIndex = 2;
        btnAddUser.Location = new Point(742, 506);
        btnAddUser.Name = "btnAddUser";
        btnAddUser.Size = new Size(188, 42);
        btnAddUser.TabIndex = 3;
        btnAddUser.Text = "Добавить пользователя";
        btnAddUser.UseVisualStyleBackColor = false;
        btnAddUser.Click += btnAddUser_Click;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(964, 576);
        Controls.Add(btnAddUser);
        Controls.Add(gridUsers);
        Controls.Add(lblLead);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "UserManagementForm";
        Text = "StudyPractice - Пользователи";
        ((System.ComponentModel.ISupportInitialize)gridUsers).EndInit();
        ResumeLayout(false);
        PerformLayout();

        AppTheme.StyleGrid(gridUsers);
        AppTheme.StylePrimaryButton(btnAddUser);
    }
}
