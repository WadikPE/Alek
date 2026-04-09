using System.Data;
using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class AuthService
{
    private readonly DbManager _db;

    public AuthService(DbManager db)
    {
        _db = db;
    }

    public async Task<UserSession?> LoginAsync(string email, string password)
    {
        using var command = new SqlCommand(
            @"SELECT TOP 1 Id, FullName, Email, [Role], ISNULL(GroupName, '') AS GroupName, PasswordHash, PasswordSalt
              FROM dbo.Users
              WHERE Email = @Email AND IsActive = 1");
        command.Parameters.AddWithValue("@Email", email);

        var table = await _db.ReadTableAsync(command);
        if (table.Rows.Count == 0)
        {
            return null;
        }

        var row = table.Rows[0];
        if (!PasswordHasher.Verify(password, row.Field<string>("PasswordHash") ?? "", row.Field<string>("PasswordSalt") ?? ""))
        {
            return null;
        }

        return new UserSession
        {
            Id = row.Field<int>("Id"),
            FullName = row.Field<string>("FullName") ?? string.Empty,
            Email = row.Field<string>("Email") ?? string.Empty,
            GroupName = row.Field<string>("GroupName") ?? string.Empty,
            Role = Enum.TryParse<UserRole>(row.Field<string>("Role"), true, out var role) ? role : UserRole.Student
        };
    }

    public async Task RegisterAsync(string fullName, string email, string password, UserRole role, string groupName)
    {
        var (hash, salt) = PasswordHasher.HashPassword(password);

        using var command = new SqlCommand(
            @"INSERT INTO dbo.Users (FullName, Email, PasswordHash, PasswordSalt, [Role], GroupName, CreatedAt, IsActive)
              VALUES (@FullName, @Email, @PasswordHash, @PasswordSalt, @Role, @GroupName, SYSDATETIME(), 1)");

        command.Parameters.AddWithValue("@FullName", fullName);
        command.Parameters.AddWithValue("@Email", email);
        command.Parameters.AddWithValue("@PasswordHash", hash);
        command.Parameters.AddWithValue("@PasswordSalt", salt);
        command.Parameters.AddWithValue("@Role", role.ToString());
        command.Parameters.AddWithValue("@GroupName", string.IsNullOrWhiteSpace(groupName) ? DBNull.Value : groupName);

        await _db.ExecuteAsync(command);
    }

    public async Task<List<UserListModel>> GetUsersAsync()
    {
        using var command = new SqlCommand(
            @"SELECT Id, FullName, Email, [Role], ISNULL(GroupName, '') AS GroupName, IsActive
              FROM dbo.Users
              ORDER BY FullName");

        var table = await _db.ReadTableAsync(command);
        return table.AsEnumerable().Select(row => new UserListModel
        {
            Id = row.Field<int>("Id"),
            FullName = row.Field<string>("FullName") ?? string.Empty,
            Email = row.Field<string>("Email") ?? string.Empty,
            Role = row.Field<string>("Role") ?? string.Empty,
            GroupName = row.Field<string>("GroupName") ?? string.Empty,
            IsActive = row.Field<bool>("IsActive")
        }).ToList();
    }
}
