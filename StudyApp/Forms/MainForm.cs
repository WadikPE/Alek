using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class MainForm : Form
{
    private readonly UserSession _session;

    public MainForm(UserSession session)
    {
        _session = session;
        InitializeComponent();
        AppTheme.StyleForm(this);
        lblUser.Text = $"{session.FullName} | {MapRole(session.Role)}";
        btnUsers.Visible = session.Role == UserRole.Administrator;
        btnCourses.Text = session.Role == UserRole.Student ? "Мои курсы" : "Курсы и дисциплины";
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadDashboardAsync();
    }

    private async Task LoadDashboardAsync()
    {
        var summary = await ServiceRegistry.Dashboard.GetSummaryAsync(_session);
        cardCoursesValue.Text = summary.ActiveCourses.ToString();
        cardAssignmentsValue.Text = summary.OpenAssignments.ToString();
        cardAverageValue.Text = summary.AverageScore.ToString("0.0");
        cardNotificationsValue.Text = summary.UnreadNotifications.ToString();
        gridNotifications.DataSource = await ServiceRegistry.Notifications.GetNotificationsAsync(_session.Id);
        AppTheme.ConfigureGridHeaders(gridNotifications, new Dictionary<string, string>
        {
            ["Title"] = "Заголовок",
            ["Message"] = "Сообщение",
            ["NotificationType"] = "Тип",
            ["IsRead"] = "Прочитано",
            ["CreatedAt"] = "Создано"
        }, "Id");
        AppTheme.ConfigureGridFillWeights(gridNotifications, new Dictionary<string, float>
        {
            ["Title"] = 18,
            ["Message"] = 38,
            ["NotificationType"] = 12,
            ["IsRead"] = 12,
            ["CreatedAt"] = 20
        });
    }

    private void btnCourses_Click(object? sender, EventArgs e)
    {
        using var form = new CourseManagementForm(_session);
        form.ShowDialog(this);
    }

    private void btnAssignments_Click(object? sender, EventArgs e)
    {
        using var form = new AssignmentCenterForm(_session);
        form.ShowDialog(this);
    }

    private void btnAnalytics_Click(object? sender, EventArgs e)
    {
        using var form = new AnalyticsForm(_session);
        form.ShowDialog(this);
    }

    private void btnProfile_Click(object? sender, EventArgs e)
    {
        using var form = new ProfileForm(_session);
        form.ShowDialog(this);
    }

    private void btnUsers_Click(object? sender, EventArgs e)
    {
        using var form = new UserManagementForm();
        form.ShowDialog(this);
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
