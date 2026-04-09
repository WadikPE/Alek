namespace StudyApp.Models;

public sealed class CourseModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string SemesterName { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;
    public int? TeacherId { get; init; }
    public string TeacherName { get; init; } = string.Empty;
}

public sealed class SemesterModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public override string ToString() => Name;
}

public sealed class SimpleUserItem
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;
    public override string ToString() => $"{FullName} ({Email})";
}

public sealed class AssignmentModel
{
    public int Id { get; init; }
    public int CourseId { get; init; }
    public string CourseTitle { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Requirements { get; init; } = string.Empty;
    public string AttachmentPath { get; init; } = string.Empty;
    public string AttachmentOriginalName { get; init; } = string.Empty;
    public DateTime DeadlineAt { get; init; }
    public decimal MaxScore { get; init; }
}

public sealed class SubmissionModel
{
    public int Id { get; init; }
    public int AssignmentId { get; init; }
    public int StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public DateTime SubmittedAt { get; init; }
    public int AttemptNumber { get; init; }
    public bool IsLate { get; init; }
    public decimal? Score { get; init; }
    public string TeacherComment { get; init; } = string.Empty;
}

public sealed class NotificationModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string NotificationType { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class UserListModel
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class DashboardSummary
{
    public int ActiveCourses { get; init; }
    public int OpenAssignments { get; init; }
    public decimal AverageScore { get; init; }
    public int UnreadNotifications { get; init; }
}

public sealed class AnalyticsRow
{
    public string Name { get; init; } = string.Empty;
    public decimal Value { get; init; }
    public string Status { get; init; } = string.Empty;
}
