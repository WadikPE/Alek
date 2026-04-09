using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class ProfileForm : Form
{
    private readonly UserSession _session;

    public ProfileForm(UserSession session)
    {
        _session = session;
        InitializeComponent();
        AppTheme.StyleForm(this);
        lblNameValue.Text = session.FullName;
        lblEmailValue.Text = session.Email;
        lblRoleValue.Text = MapRole(session.Role);
        lblGroupValue.Text = string.IsNullOrWhiteSpace(session.GroupName) ? "Не указана" : session.GroupName;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        gridNotifications.DataSource = await ServiceRegistry.Notifications.GetNotificationsAsync(_session.Id);
        AppTheme.ConfigureGridHeaders(gridNotifications, new Dictionary<string, string>
        {
            ["Title"] = "Заголовок",
            ["Message"] = "Сообщение",
            ["NotificationType"] = "Тип",
            ["IsRead"] = "Прочитано",
            ["CreatedAt"] = "Создано"
        }, "Id");
    }

    private async void btnMarkRead_Click(object? sender, EventArgs e)
    {
        if (gridNotifications.CurrentRow?.DataBoundItem is not NotificationModel notification)
        {
            return;
        }

        await ServiceRegistry.Notifications.MarkAsReadAsync(notification.Id);
        gridNotifications.DataSource = await ServiceRegistry.Notifications.GetNotificationsAsync(_session.Id);
        AppTheme.ConfigureGridHeaders(gridNotifications, new Dictionary<string, string>
        {
            ["Title"] = "Заголовок",
            ["Message"] = "Сообщение",
            ["NotificationType"] = "Тип",
            ["IsRead"] = "Прочитано",
            ["CreatedAt"] = "Создано"
        }, "Id");
    }

    private static string MapRole(UserRole role)
    {
        return role switch
        {
            UserRole.Student => "Студент",
            UserRole.Teacher => "Преподаватель",
            _ => "Администратор"
        };
    }
}
