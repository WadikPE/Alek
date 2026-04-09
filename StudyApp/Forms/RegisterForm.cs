using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
        AppTheme.StyleForm(this);
        AppTheme.StyleTextBox(txtFullName);
        AppTheme.StyleTextBox(txtEmail);
        AppTheme.StyleTextBox(txtPassword);
        AppTheme.StyleTextBox(txtGroup);
        AppTheme.StyleComboBox(cmbRole);
        cmbRole.DataSource = Enum.GetValues<UserRole>().ToList();
    }

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text) ||
            string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            lblStatus.Text = "Заполните обязательные поля.";
            return;
        }

        try
        {
            await ServiceRegistry.Auth.RegisterAsync(
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text,
                (UserRole)cmbRole.SelectedItem!,
                txtGroup.Text.Trim());

            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = "Пользователь успешно создан.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }
}
