using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class UserManagementForm : Form
{
    public UserManagementForm()
    {
        InitializeComponent();
        AppTheme.StyleForm(this);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        gridUsers.DataSource = await ServiceRegistry.Auth.GetUsersAsync();
        AppTheme.ConfigureGridHeaders(gridUsers, new Dictionary<string, string>
        {
            ["FullName"] = "ФИО",
            ["Email"] = "E-mail",
            ["Role"] = "Роль",
            ["GroupName"] = "Группа",
            ["IsActive"] = "Активен"
        }, "Id");
    }

    private async void btnAddUser_Click(object sender, EventArgs e)
    {
        using var registerForm = new RegisterForm();
        registerForm.ShowDialog(this);
        await LoadUsersAsync();
    }
}
