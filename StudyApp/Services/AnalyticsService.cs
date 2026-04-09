using System.Data;
using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class AnalyticsService
{
    private readonly DbManager _db;

    public AnalyticsService(DbManager db)
    {
        _db = db;
    }

    public async Task<List<AnalyticsRow>> GetAverageScoresAsync(UserSession session)
    {
        var sql = session.Role == UserRole.Student
            ? @"SELECT a.Title AS [Name], CAST(ISNULL(s.Score, 0) AS DECIMAL(10,2)) AS [Value],
                       CASE WHEN s.Score IS NULL THEN N'Не проверено' ELSE N'Есть оценка' END AS [Status]
                FROM dbo.Assignments a
                INNER JOIN dbo.CourseStudents cs ON cs.CourseId = a.CourseId AND cs.StudentId = @UserId
                LEFT JOIN dbo.Submissions s ON s.AssignmentId = a.Id AND s.StudentId = @UserId
                ORDER BY a.DeadlineAt"
            : @"SELECT u.FullName AS [Name], CAST(ISNULL(AVG(s.Score), 0) AS DECIMAL(10,2)) AS [Value],
                       CASE WHEN AVG(s.Score) < 60 THEN N'Риск' ELSE N'Стабильно' END AS [Status]
                FROM dbo.Users u
                LEFT JOIN dbo.Submissions s ON s.StudentId = u.Id
                WHERE u.Role = 'Student'
                GROUP BY u.FullName
                ORDER BY [Value]";

        using var command = new SqlCommand(sql);
        command.Parameters.AddWithValue("@UserId", session.Id);
        var table = await _db.ReadTableAsync(command);

        return table.AsEnumerable().Select(row => new AnalyticsRow
        {
            Name = row.Field<string>("Name") ?? string.Empty,
            Value = row.Field<decimal>("Value"),
            Status = row.Field<string>("Status") ?? string.Empty
        }).ToList();
    }

    public async Task<List<AnalyticsRow>> GetDebtsAsync(UserSession session)
    {
        var sql = session.Role == UserRole.Student
            ? @"SELECT a.Title AS [Name], 0 AS [Value],
                       CASE WHEN a.DeadlineAt < SYSDATETIME() THEN N'Просрочено' ELSE N'Ожидается' END AS [Status]
                FROM dbo.Assignments a
                INNER JOIN dbo.CourseStudents cs ON cs.CourseId = a.CourseId AND cs.StudentId = @UserId
                LEFT JOIN dbo.Submissions s ON s.AssignmentId = a.Id AND s.StudentId = @UserId
                WHERE s.Id IS NULL
                ORDER BY a.DeadlineAt"
            : @"SELECT u.FullName AS [Name], COUNT(s.Id) AS [Value], N'Низкая активность' AS [Status]
                FROM dbo.Users u
                LEFT JOIN dbo.Submissions s ON s.StudentId = u.Id
                WHERE u.Role = 'Student'
                GROUP BY u.FullName
                HAVING COUNT(s.Id) < 2
                ORDER BY [Value]";

        using var command = new SqlCommand(sql);
        command.Parameters.AddWithValue("@UserId", session.Id);
        var table = await _db.ReadTableAsync(command);

        return table.AsEnumerable().Select(row => new AnalyticsRow
        {
            Name = row.Field<string>("Name") ?? string.Empty,
            Value = Convert.ToDecimal(row["Value"]),
            Status = row.Field<string>("Status") ?? string.Empty
        }).ToList();
    }
}
