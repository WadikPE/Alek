using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class DashboardService
{
    private readonly DbManager _db;

    public DashboardService(DbManager db)
    {
        _db = db;
    }

    public async Task<DashboardSummary> GetSummaryAsync(UserSession session)
    {
        using var command = new SqlCommand(
            @"SELECT
                (SELECT COUNT(*) FROM dbo.Courses c
                    WHERE (@Role = 'Administrator')
                       OR (@Role = 'Teacher' AND c.TeacherId = @UserId)
                       OR (@Role = 'Student' AND EXISTS (
                            SELECT 1 FROM dbo.CourseStudents cs WHERE cs.CourseId = c.Id AND cs.StudentId = @UserId))
                ) AS ActiveCourses,
                (SELECT COUNT(*) FROM dbo.Assignments a
                    INNER JOIN dbo.Courses c ON c.Id = a.CourseId
                    WHERE a.DeadlineAt >= SYSDATETIME()
                      AND ((@Role = 'Administrator')
                       OR (@Role = 'Teacher' AND c.TeacherId = @UserId)
                       OR (@Role = 'Student' AND EXISTS (
                            SELECT 1 FROM dbo.CourseStudents cs WHERE cs.CourseId = c.Id AND cs.StudentId = @UserId)))
                ) AS OpenAssignments,
                (SELECT CAST(ISNULL(AVG(s.Score), 0) AS DECIMAL(10,2))
                    FROM dbo.Submissions s
                    WHERE s.Score IS NOT NULL
                      AND (@Role <> 'Student' OR s.StudentId = @UserId)
                ) AS AverageScore,
                (SELECT COUNT(*) FROM dbo.Notifications WHERE UserId = @UserId AND IsRead = 0) AS UnreadNotifications");

        command.Parameters.AddWithValue("@UserId", session.Id);
        command.Parameters.AddWithValue("@Role", session.Role.ToString());
        var table = await _db.ReadTableAsync(command);
        var row = table.Rows[0];

        return new DashboardSummary
        {
            ActiveCourses = Convert.ToInt32(row["ActiveCourses"]),
            OpenAssignments = Convert.ToInt32(row["OpenAssignments"]),
            AverageScore = Convert.ToDecimal(row["AverageScore"]),
            UnreadNotifications = Convert.ToInt32(row["UnreadNotifications"])
        };
    }
}
