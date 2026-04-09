using System.Data;
using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class AssignmentService
{
    private readonly DbManager _db;

    public AssignmentService(DbManager db)
    {
        _db = db;
    }

    public async Task<List<AssignmentModel>> GetAssignmentsAsync(UserSession session, int? courseId = null)
    {
        var sql = session.Role switch
        {
            UserRole.Student =>
                @"SELECT a.Id, a.CourseId, c.Title AS CourseTitle, a.Title, ISNULL(a.Description, '') AS Description,
                         ISNULL(a.Requirements, '') AS Requirements, ISNULL(a.AttachmentPath, '') AS AttachmentPath,
                         ISNULL(a.AttachmentOriginalName, '') AS AttachmentOriginalName, a.DeadlineAt, a.MaxScore
                  FROM dbo.Assignments a
                  INNER JOIN dbo.Courses c ON c.Id = a.CourseId
                  INNER JOIN dbo.CourseStudents cs ON cs.CourseId = c.Id
                  WHERE cs.StudentId = @UserId",
            UserRole.Teacher =>
                @"SELECT a.Id, a.CourseId, c.Title AS CourseTitle, a.Title, ISNULL(a.Description, '') AS Description,
                         ISNULL(a.Requirements, '') AS Requirements, ISNULL(a.AttachmentPath, '') AS AttachmentPath,
                         ISNULL(a.AttachmentOriginalName, '') AS AttachmentOriginalName, a.DeadlineAt, a.MaxScore
                  FROM dbo.Assignments a
                  INNER JOIN dbo.Courses c ON c.Id = a.CourseId
                  WHERE c.TeacherId = @UserId",
            _ =>
                @"SELECT a.Id, a.CourseId, c.Title AS CourseTitle, a.Title, ISNULL(a.Description, '') AS Description,
                         ISNULL(a.Requirements, '') AS Requirements, ISNULL(a.AttachmentPath, '') AS AttachmentPath,
                         ISNULL(a.AttachmentOriginalName, '') AS AttachmentOriginalName, a.DeadlineAt, a.MaxScore
                  FROM dbo.Assignments a
                  INNER JOIN dbo.Courses c ON c.Id = a.CourseId
                  WHERE 1 = 1"
        };

        if (courseId.HasValue)
        {
            sql += " AND a.CourseId = @CourseId";
        }

        sql += " ORDER BY a.DeadlineAt DESC";

        using var command = new SqlCommand(sql);
        command.Parameters.AddWithValue("@UserId", session.Id);
        if (courseId.HasValue)
        {
            command.Parameters.AddWithValue("@CourseId", courseId.Value);
        }

        var table = await _db.ReadTableAsync(command);
        return table.AsEnumerable().Select(row => new AssignmentModel
        {
            Id = row.Field<int>("Id"),
            CourseId = row.Field<int>("CourseId"),
            CourseTitle = row.Field<string>("CourseTitle") ?? string.Empty,
            Title = row.Field<string>("Title") ?? string.Empty,
            Description = row.Field<string>("Description") ?? string.Empty,
            Requirements = row.Field<string>("Requirements") ?? string.Empty,
            AttachmentPath = row.Field<string>("AttachmentPath") ?? string.Empty,
            AttachmentOriginalName = row.Field<string>("AttachmentOriginalName") ?? string.Empty,
            DeadlineAt = row.Field<DateTime>("DeadlineAt"),
            MaxScore = row.Field<decimal>("MaxScore")
        }).ToList();
    }

    public async Task CreateAssignmentAsync(int courseId, string title, string description, string requirements, DateTime deadlineAt, decimal maxScore, string attachmentPath, string attachmentName, int creatorUserId)
    {
        using var command = new SqlCommand(
            @"INSERT INTO dbo.Assignments
              (CourseId, Title, Description, Requirements, AttachmentPath, AttachmentOriginalName, DeadlineAt, MaxScore, CreatedAt, CreatedByUserId)
              VALUES
              (@CourseId, @Title, @Description, @Requirements, @AttachmentPath, @AttachmentOriginalName, @DeadlineAt, @MaxScore, SYSDATETIME(), @CreatedByUserId)");

        command.Parameters.AddWithValue("@CourseId", courseId);
        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description);
        command.Parameters.AddWithValue("@Requirements", string.IsNullOrWhiteSpace(requirements) ? DBNull.Value : requirements);
        command.Parameters.AddWithValue("@AttachmentPath", string.IsNullOrWhiteSpace(attachmentPath) ? DBNull.Value : attachmentPath);
        command.Parameters.AddWithValue("@AttachmentOriginalName", string.IsNullOrWhiteSpace(attachmentName) ? DBNull.Value : attachmentName);
        command.Parameters.AddWithValue("@DeadlineAt", deadlineAt);
        command.Parameters.AddWithValue("@MaxScore", maxScore);
        command.Parameters.AddWithValue("@CreatedByUserId", creatorUserId);
        await _db.ExecuteAsync(command);

        using var notificationCommand = new SqlCommand(
            @"INSERT INTO dbo.Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt)
              SELECT StudentId, @Title, @Message, 'Assignment', 0, SYSDATETIME()
              FROM dbo.CourseStudents
              WHERE CourseId = @CourseId");
        notificationCommand.Parameters.AddWithValue("@CourseId", courseId);
        notificationCommand.Parameters.AddWithValue("@Title", "Новое задание");
        notificationCommand.Parameters.AddWithValue("@Message", $"Добавлено новое задание: {title}");
        await _db.ExecuteAsync(notificationCommand);
    }

    public async Task<List<SubmissionModel>> GetSubmissionsAsync(UserSession session, int assignmentId)
    {
        var sql = session.Role == UserRole.Student
            ? @"SELECT s.Id, s.AssignmentId, s.StudentId, u.FullName AS StudentName, s.FilePath, s.OriginalFileName,
                       s.SubmittedAt, s.AttemptNumber, s.IsLate, s.Score, ISNULL(s.TeacherComment, '') AS TeacherComment
                FROM dbo.Submissions s
                INNER JOIN dbo.Users u ON u.Id = s.StudentId
                WHERE s.AssignmentId = @AssignmentId AND s.StudentId = @UserId
                ORDER BY s.SubmittedAt DESC"
            : @"SELECT s.Id, s.AssignmentId, s.StudentId, u.FullName AS StudentName, s.FilePath, s.OriginalFileName,
                       s.SubmittedAt, s.AttemptNumber, s.IsLate, s.Score, ISNULL(s.TeacherComment, '') AS TeacherComment
                FROM dbo.Submissions s
                INNER JOIN dbo.Users u ON u.Id = s.StudentId
                WHERE s.AssignmentId = @AssignmentId
                ORDER BY s.SubmittedAt DESC";

        using var command = new SqlCommand(sql);
        command.Parameters.AddWithValue("@AssignmentId", assignmentId);
        command.Parameters.AddWithValue("@UserId", session.Id);
        var table = await _db.ReadTableAsync(command);

        return table.AsEnumerable().Select(row => new SubmissionModel
        {
            Id = row.Field<int>("Id"),
            AssignmentId = row.Field<int>("AssignmentId"),
            StudentId = row.Field<int>("StudentId"),
            StudentName = row.Field<string>("StudentName") ?? string.Empty,
            FilePath = row.Field<string>("FilePath") ?? string.Empty,
            OriginalFileName = row.Field<string>("OriginalFileName") ?? string.Empty,
            SubmittedAt = row.Field<DateTime>("SubmittedAt"),
            AttemptNumber = row.Field<int>("AttemptNumber"),
            IsLate = row.Field<bool>("IsLate"),
            Score = row.IsNull("Score") ? null : row.Field<decimal>("Score"),
            TeacherComment = row.Field<string>("TeacherComment") ?? string.Empty
        }).ToList();
    }

    public async Task SubmitWorkAsync(int assignmentId, int studentId, string sourceFile, DateTime deadlineAt, string notes)
    {
        var attemptNumber = await GetNextAttemptNumberAsync(assignmentId, studentId);
        var assignmentFolder = Path.Combine(AppConfiguration.StorageRoot, "Submissions", $"Assignment_{assignmentId}");
        Directory.CreateDirectory(assignmentFolder);
        var destinationFile = Path.Combine(assignmentFolder, $"{studentId}_{attemptNumber}_{Path.GetFileName(sourceFile)}");
        File.Copy(sourceFile, destinationFile, true);

        using var command = new SqlCommand(
            @"INSERT INTO dbo.Submissions
              (AssignmentId, StudentId, FilePath, OriginalFileName, SubmittedAt, AttemptNumber, IsLate, Notes, Score, TeacherComment, GradedAt)
              VALUES
              (@AssignmentId, @StudentId, @FilePath, @OriginalFileName, SYSDATETIME(), @AttemptNumber, @IsLate, @Notes, NULL, NULL, NULL)");

        command.Parameters.AddWithValue("@AssignmentId", assignmentId);
        command.Parameters.AddWithValue("@StudentId", studentId);
        command.Parameters.AddWithValue("@FilePath", destinationFile);
        command.Parameters.AddWithValue("@OriginalFileName", Path.GetFileName(sourceFile));
        command.Parameters.AddWithValue("@AttemptNumber", attemptNumber);
        command.Parameters.AddWithValue("@IsLate", DateTime.Now > deadlineAt);
        command.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes);
        await _db.ExecuteAsync(command);
    }

    public async Task GradeSubmissionAsync(int submissionId, decimal score, string comment, int teacherId, int studentId)
    {
        using var command = new SqlCommand(
            @"UPDATE dbo.Submissions
              SET Score = @Score,
                  TeacherComment = @Comment,
                  GradedAt = SYSDATETIME(),
                  CheckedByTeacherId = @TeacherId
              WHERE Id = @SubmissionId");

        command.Parameters.AddWithValue("@SubmissionId", submissionId);
        command.Parameters.AddWithValue("@Score", score);
        command.Parameters.AddWithValue("@Comment", string.IsNullOrWhiteSpace(comment) ? DBNull.Value : comment);
        command.Parameters.AddWithValue("@TeacherId", teacherId);
        await _db.ExecuteAsync(command);

        using var notificationCommand = new SqlCommand(
            @"INSERT INTO dbo.Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt)
              VALUES (@UserId, @Title, @Message, 'Grade', 0, SYSDATETIME())");
        notificationCommand.Parameters.AddWithValue("@UserId", studentId);
        notificationCommand.Parameters.AddWithValue("@Title", "Оценка выставлена");
        notificationCommand.Parameters.AddWithValue("@Message", "Преподаватель проверил работу и оставил комментарий.");
        await _db.ExecuteAsync(notificationCommand);
    }

    public string CopyAssignmentAttachment(string sourceFile)
    {
        var folder = Path.Combine(AppConfiguration.StorageRoot, "Assignments");
        Directory.CreateDirectory(folder);
        var destination = Path.Combine(folder, $"{Guid.NewGuid():N}_{Path.GetFileName(sourceFile)}");
        File.Copy(sourceFile, destination, true);
        return destination;
    }

    private async Task<int> GetNextAttemptNumberAsync(int assignmentId, int studentId)
    {
        using var command = new SqlCommand("SELECT ISNULL(MAX(AttemptNumber), 0) + 1 FROM dbo.Submissions WHERE AssignmentId = @AssignmentId AND StudentId = @StudentId");
        command.Parameters.AddWithValue("@AssignmentId", assignmentId);
        command.Parameters.AddWithValue("@StudentId", studentId);
        return Convert.ToInt32(await _db.ScalarAsync(command));
    }
}
