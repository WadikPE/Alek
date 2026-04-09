using System.Data;
using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class CourseService
{
    private readonly DbManager _db;

    public CourseService(DbManager db)
    {
        _db = db;
    }

    public async Task<List<CourseModel>> GetCoursesAsync(UserSession session)
    {
        var sql = session.Role switch
        {
            UserRole.Student =>
                @"SELECT c.Id, c.Title, ISNULL(c.Description, '') AS Description, ISNULL(c.SemesterName, '') AS SemesterName,
                         ISNULL(c.GroupName, '') AS GroupName, c.TeacherId, ISNULL(t.FullName, '') AS TeacherName
                  FROM dbo.CourseStudents cs
                  INNER JOIN dbo.Courses c ON c.Id = cs.CourseId
                  LEFT JOIN dbo.Users t ON t.Id = c.TeacherId
                  WHERE cs.StudentId = @UserId
                  ORDER BY c.Title",
            UserRole.Teacher =>
                @"SELECT c.Id, c.Title, ISNULL(c.Description, '') AS Description, ISNULL(c.SemesterName, '') AS SemesterName,
                         ISNULL(c.GroupName, '') AS GroupName, c.TeacherId, ISNULL(t.FullName, '') AS TeacherName
                  FROM dbo.Courses c
                  LEFT JOIN dbo.Users t ON t.Id = c.TeacherId
                  WHERE c.TeacherId = @UserId
                  ORDER BY c.Title",
            _ =>
                @"SELECT c.Id, c.Title, ISNULL(c.Description, '') AS Description, ISNULL(c.SemesterName, '') AS SemesterName,
                         ISNULL(c.GroupName, '') AS GroupName, c.TeacherId, ISNULL(t.FullName, '') AS TeacherName
                  FROM dbo.Courses c
                  LEFT JOIN dbo.Users t ON t.Id = c.TeacherId
                  ORDER BY c.Title"
        };

        using var command = new SqlCommand(sql);
        command.Parameters.AddWithValue("@UserId", session.Id);
        var table = await _db.ReadTableAsync(command);

        return table.AsEnumerable().Select(row => new CourseModel
        {
            Id = row.Field<int>("Id"),
            Title = row.Field<string>("Title") ?? string.Empty,
            Description = row.Field<string>("Description") ?? string.Empty,
            SemesterName = row.Field<string>("SemesterName") ?? string.Empty,
            GroupName = row.Field<string>("GroupName") ?? string.Empty,
            TeacherId = row.IsNull("TeacherId") ? null : row.Field<int>("TeacherId"),
            TeacherName = row.Field<string>("TeacherName") ?? string.Empty
        }).ToList();
    }

    public async Task<List<SimpleUserItem>> GetTeachersAsync()
    {
        using var command = new SqlCommand(
            "SELECT Id, FullName, Email, ISNULL(GroupName, '') AS GroupName FROM dbo.Users WHERE [Role] = 'Teacher' AND IsActive = 1 ORDER BY FullName");
        return await LoadUsersAsync(command);
    }

    public async Task<List<SimpleUserItem>> GetStudentsAsync()
    {
        using var command = new SqlCommand(
            "SELECT Id, FullName, Email, ISNULL(GroupName, '') AS GroupName FROM dbo.Users WHERE [Role] = 'Student' AND IsActive = 1 ORDER BY FullName");
        return await LoadUsersAsync(command);
    }

    public async Task CreateCourseAsync(string title, string description, string semesterName, string groupName, int? teacherId)
    {
        using var command = new SqlCommand(
            @"INSERT INTO dbo.Courses (Title, Description, SemesterName, GroupName, TeacherId, CreatedAt)
              VALUES (@Title, @Description, @SemesterName, @GroupName, @TeacherId, SYSDATETIME())");

        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description);
        command.Parameters.AddWithValue("@SemesterName", string.IsNullOrWhiteSpace(semesterName) ? DBNull.Value : semesterName);
        command.Parameters.AddWithValue("@GroupName", string.IsNullOrWhiteSpace(groupName) ? DBNull.Value : groupName);
        command.Parameters.AddWithValue("@TeacherId", teacherId.HasValue ? teacherId.Value : DBNull.Value);
        await _db.ExecuteAsync(command);
    }

    public async Task EnrollStudentAsync(int courseId, int studentId)
    {
        using var command = new SqlCommand(
            @"IF NOT EXISTS (SELECT 1 FROM dbo.CourseStudents WHERE CourseId = @CourseId AND StudentId = @StudentId)
              BEGIN
                  INSERT INTO dbo.CourseStudents (CourseId, StudentId, EnrolledAt)
                  VALUES (@CourseId, @StudentId, SYSDATETIME())
              END");

        command.Parameters.AddWithValue("@CourseId", courseId);
        command.Parameters.AddWithValue("@StudentId", studentId);
        await _db.ExecuteAsync(command);
    }

    private async Task<List<SimpleUserItem>> LoadUsersAsync(SqlCommand command)
    {
        var table = await _db.ReadTableAsync(command);
        return table.AsEnumerable().Select(row => new SimpleUserItem
        {
            Id = row.Field<int>("Id"),
            FullName = row.Field<string>("FullName") ?? string.Empty,
            Email = row.Field<string>("Email") ?? string.Empty,
            GroupName = row.Field<string>("GroupName") ?? string.Empty
        }).ToList();
    }
}
