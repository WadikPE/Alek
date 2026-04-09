using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class CourseManagementForm : Form
{
    private readonly UserSession _session;
    private List<CourseModel> _courses = new();
    private List<SimpleUserItem> _teachers = new();
    private List<SimpleUserItem> _students = new();

    public CourseManagementForm(UserSession session)
    {
        _session = session;
        InitializeComponent();
        AppTheme.StyleForm(this);
        AppTheme.StyleTextBox(txtTitle);
        AppTheme.StyleTextBox(txtDescription);
        AppTheme.StyleTextBox(txtGroup);
        AppTheme.StyleTextBox(txtSemester);
        AppTheme.StyleComboBox(cmbTeacher);
        AppTheme.StyleComboBox(cmbStudent);
        ConfigureLayoutByRole();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        _courses = await ServiceRegistry.Courses.GetCoursesAsync(_session);
        _teachers = await ServiceRegistry.Courses.GetTeachersAsync();
        _students = await ServiceRegistry.Courses.GetStudentsAsync();

        gridCourses.DataSource = _courses;
        AppTheme.ConfigureGridHeaders(gridCourses, new Dictionary<string, string>
        {
            ["Title"] = "Курс",
            ["Description"] = "Описание",
            ["SemesterName"] = "Семестр",
            ["GroupName"] = "Группа",
            ["TeacherName"] = "Преподаватель"
        }, "Id", "TeacherId");
        AppTheme.ConfigureGridFillWeights(gridCourses, new Dictionary<string, float>
        {
            ["Title"] = 18,
            ["Description"] = 28,
            ["SemesterName"] = 18,
            ["GroupName"] = 14,
            ["TeacherName"] = 22
        });

        cmbTeacher.DataSource = _teachers;
        cmbStudent.DataSource = _students;

        var canEdit = _session.Role != UserRole.Student;
        btnCreateCourse.Enabled = canEdit;
        btnEnroll.Enabled = canEdit;
        txtTitle.Enabled = canEdit;
        txtDescription.Enabled = canEdit;
        txtGroup.Enabled = canEdit;
        txtSemester.Enabled = canEdit;
        cmbTeacher.Enabled = canEdit;
        cmbStudent.Enabled = canEdit;
    }

    private void ConfigureLayoutByRole()
    {
        var isStudent = _session.Role == UserRole.Student;
        lblHeader.Text = isStudent ? "Мои курсы" : "Курсы и дисциплины";
        Text = isStudent ? "StudyPractice - Мои курсы" : "StudyPractice - Курсы и дисциплины";

        if (!isStudent)
        {
            return;
        }

        pnlEditor.Visible = false;
        ClientSize = new Size(1180, 660);
        gridCourses.Location = new Point(31, 82);
        gridCourses.Size = new Size(1118, 540);
    }

    private async void btnCreateCourse_Click(object? sender, EventArgs e)
    {
        try
        {
            await ServiceRegistry.Courses.CreateCourseAsync(
                txtTitle.Text.Trim(),
                txtDescription.Text.Trim(),
                txtSemester.Text.Trim(),
                txtGroup.Text.Trim(),
                (cmbTeacher.SelectedItem as SimpleUserItem)?.Id);

            await LoadDataAsync();
            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = "Курс сохранён.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }

    private async void btnEnroll_Click(object? sender, EventArgs e)
    {
        if (gridCourses.CurrentRow?.DataBoundItem is not CourseModel course || cmbStudent.SelectedItem is not SimpleUserItem student)
        {
            lblStatus.Text = "Выберите курс и студента.";
            return;
        }

        try
        {
            await ServiceRegistry.Courses.EnrollStudentAsync(course.Id, student.Id);
            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = $"Студент {student.FullName} добавлен в курс.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }
}
