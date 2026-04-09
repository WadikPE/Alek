using StudyApp.Models;
using StudyApp.Services;
using StudyApp.UI;

namespace StudyApp.Forms;

public partial class AssignmentCenterForm : Form
{
    private readonly UserSession _session;
    private List<CourseModel> _courses = new();
    private List<AssignmentModel> _assignments = new();
    private string _selectedAttachment = string.Empty;
    private string _selectedSubmission = string.Empty;

    public AssignmentCenterForm(UserSession session)
    {
        _session = session;
        InitializeComponent();
        AppTheme.StyleForm(this);
        AppTheme.StyleGrid(gridAssignments);
        AppTheme.StyleGrid(gridSubmissions);
        AppTheme.StyleComboBox(cmbCourse);
        AppTheme.StyleTextBox(txtTitle);
        AppTheme.StyleTextBox(txtDescription);
        AppTheme.StyleTextBox(txtRequirements);
        AppTheme.StyleDateTimePicker(dtDeadline);
        AppTheme.StyleNumeric(numMaxScore);
        AppTheme.StyleTextBox(txtSubmissionNote);
        AppTheme.StyleNumeric(numScore);
        AppTheme.StyleTextBox(txtComment);
        AppTheme.StyleGhostButton(btnAttachFile);
        AppTheme.StylePrimaryButton(btnCreateAssignment);
        AppTheme.StyleGhostButton(btnChooseSubmission);
        AppTheme.StylePrimaryButton(btnSubmit);
        AppTheme.StylePrimaryButton(btnGrade);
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
        cmbCourse.DataSource = _courses;
        cmbCourse.DisplayMember = nameof(CourseModel.Title);

        if (_courses.Count > 0)
        {
            await LoadAssignmentsAsync(_courses[0].Id);
        }
        else
        {
            lblCurrentAssignment.Text = "Нет доступных курсов";
        }

        var isTeacher = _session.Role != UserRole.Student;
        btnCreateAssignment.Enabled = isTeacher;
        txtTitle.Enabled = isTeacher;
        txtDescription.Enabled = isTeacher;
        txtRequirements.Enabled = isTeacher;
        dtDeadline.Enabled = isTeacher;
        numMaxScore.Enabled = isTeacher;
        btnAttachFile.Enabled = isTeacher;
        btnSubmit.Enabled = _session.Role == UserRole.Student;
        btnGrade.Enabled = isTeacher;
    }

    private void ConfigureLayoutByRole()
    {
        var isTeacher = _session.Role != UserRole.Student;

        pnlCreateCard.Visible = isTeacher;
        pnlReviewCard.Visible = isTeacher;
        pnlSubmitCard.Visible = !isTeacher;
    }

    private async Task LoadAssignmentsAsync(int courseId)
    {
        _assignments = await ServiceRegistry.Assignments.GetAssignmentsAsync(_session, courseId);
        gridAssignments.DataSource = _assignments;
        AppTheme.StyleGrid(gridAssignments);
        AppTheme.ConfigureGridHeaders(gridAssignments, new Dictionary<string, string>
        {
            ["CourseTitle"] = "Курс",
            ["Title"] = "Задание",
            ["Description"] = "Описание",
            ["Requirements"] = "Требования",
            ["AttachmentOriginalName"] = "Файл",
            ["DeadlineAt"] = "Дедлайн",
            ["MaxScore"] = "Макс. балл"
        }, "Id", "CourseId", "AttachmentPath");
        AppTheme.ConfigureGridFillWeights(gridAssignments, new Dictionary<string, float>
        {
            ["CourseTitle"] = 13,
            ["Title"] = 14,
            ["Description"] = 18,
            ["Requirements"] = 21,
            ["AttachmentOriginalName"] = 16,
            ["DeadlineAt"] = 16,
            ["MaxScore"] = 12
        });

        if (_assignments.Count > 0)
        {
            gridAssignments.Rows[0].Selected = true;
            await LoadSubmissionsAsync(_assignments[0]);
        }
        else
        {
            gridSubmissions.DataSource = null;
            lblCurrentAssignment.Text = "По выбранному курсу пока нет заданий";
        }
    }

    private async Task LoadSubmissionsAsync(AssignmentModel assignment)
    {
        gridSubmissions.DataSource = await ServiceRegistry.Assignments.GetSubmissionsAsync(_session, assignment.Id);
        AppTheme.StyleGrid(gridSubmissions);
        AppTheme.ConfigureGridHeaders(gridSubmissions, new Dictionary<string, string>
        {
            ["StudentName"] = "Студент",
            ["OriginalFileName"] = "Файл",
            ["SubmittedAt"] = "Дата сдачи",
            ["AttemptNumber"] = "Попытка",
            ["IsLate"] = "Просрочено",
            ["Score"] = "Оценка",
            ["TeacherComment"] = "Комментарий"
        }, "Id", "AssignmentId", "StudentId", "FilePath");
        AppTheme.ConfigureGridFillWeights(gridSubmissions, new Dictionary<string, float>
        {
            ["StudentName"] = 22,
            ["OriginalFileName"] = 20,
            ["SubmittedAt"] = 16,
            ["AttemptNumber"] = 10,
            ["IsLate"] = 12,
            ["Score"] = 10,
            ["TeacherComment"] = 18
        });

        lblCurrentAssignment.Text = $"Задание: {assignment.Title} | дедлайн {assignment.DeadlineAt:g}";
    }

    private async void cmbCourse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbCourse.SelectedItem is CourseModel course)
        {
            await LoadAssignmentsAsync(course.Id);
        }
    }

    private async void gridAssignments_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridAssignments.CurrentRow?.DataBoundItem is AssignmentModel assignment)
        {
            await LoadSubmissionsAsync(assignment);
        }
    }

    private void btnAttachFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Документы|*.pdf;*.doc;*.docx;*.ppt;*.pptx;*.zip;*.rar|Все файлы|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _selectedAttachment = dialog.FileName;
            lblAttachment.Text = Path.GetFileName(dialog.FileName);
        }
    }

    private async void btnCreateAssignment_Click(object? sender, EventArgs e)
    {
        if (cmbCourse.SelectedItem is not CourseModel course)
        {
            lblStatus.Text = "Выберите курс.";
            return;
        }

        try
        {
            var attachmentPath = string.IsNullOrWhiteSpace(_selectedAttachment)
                ? string.Empty
                : ServiceRegistry.Assignments.CopyAssignmentAttachment(_selectedAttachment);

            await ServiceRegistry.Assignments.CreateAssignmentAsync(
                course.Id,
                txtTitle.Text.Trim(),
                txtDescription.Text.Trim(),
                txtRequirements.Text.Trim(),
                dtDeadline.Value,
                numMaxScore.Value,
                attachmentPath,
                string.IsNullOrWhiteSpace(_selectedAttachment) ? string.Empty : Path.GetFileName(_selectedAttachment),
                _session.Id);

            await LoadAssignmentsAsync(course.Id);
            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = "Задание добавлено.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }

    private void btnChooseSubmission_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Архивы и документы|*.zip;*.rar;*.7z;*.pdf;*.doc;*.docx;*.cs;*.txt|Все файлы|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _selectedSubmission = dialog.FileName;
            lblSubmissionFile.Text = Path.GetFileName(dialog.FileName);
        }
    }

    private async void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (gridAssignments.CurrentRow?.DataBoundItem is not AssignmentModel assignment || string.IsNullOrWhiteSpace(_selectedSubmission))
        {
            lblStatus.Text = "Выберите задание и файл.";
            return;
        }

        try
        {
            await ServiceRegistry.Assignments.SubmitWorkAsync(assignment.Id, _session.Id, _selectedSubmission, assignment.DeadlineAt, txtSubmissionNote.Text.Trim());
            await LoadSubmissionsAsync(assignment);
            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = "Работа загружена.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }

    private async void btnGrade_Click(object? sender, EventArgs e)
    {
        if (gridSubmissions.CurrentRow?.DataBoundItem is not SubmissionModel submission)
        {
            lblStatus.Text = "Выберите отправленную работу.";
            return;
        }

        try
        {
            await ServiceRegistry.Assignments.GradeSubmissionAsync(submission.Id, numScore.Value, txtComment.Text.Trim(), _session.Id, submission.StudentId);
            if (gridAssignments.CurrentRow?.DataBoundItem is AssignmentModel assignment)
            {
                await LoadSubmissionsAsync(assignment);
            }

            lblStatus.ForeColor = AppTheme.Success;
            lblStatus.Text = "Оценка сохранена.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
        }
    }
}
