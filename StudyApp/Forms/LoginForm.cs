using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        AppTheme.StyleForm(this);
        AppTheme.StyleTextBox(txtEmail);
        AppTheme.StyleTextBox(txtPassword);
    }

    private async void btnSignIn_Click(object? sender, EventArgs e)
    {
        try
        {
            btnSignIn.Enabled = false;
            lblStatus.Text = "Проверяем учетную запись...";

            var session = await ServiceRegistry.Auth.LoginAsync(txtEmail.Text.Trim(), txtPassword.Text);
            if (session is null)
            {
                lblStatus.Text = "Неверный e-mail или пароль.";
                return;
            }

            Hide();
            using var mainForm = new MainForm(session);
            mainForm.ShowDialog(this);
            txtPassword.Clear();
            lblStatus.Text = string.Empty;
            Show();
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Ошибка подключения: {ex.Message}";
        }
        finally
        {
            btnSignIn.Enabled = true;
        }
    }
}
