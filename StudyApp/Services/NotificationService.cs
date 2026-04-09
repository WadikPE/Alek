using System.Data;
using Microsoft.Data.SqlClient;
using StudyApp.Data;
using StudyApp.Models;

namespace StudyApp.Services;

public sealed class NotificationService
{
    private readonly DbManager _db;

    public NotificationService(DbManager db)
    {
        _db = db;
    }

    public async Task<List<NotificationModel>> GetNotificationsAsync(int userId)
    {
        using var command = new SqlCommand(
            @"SELECT Id, Title, Message, NotificationType, IsRead, CreatedAt
              FROM dbo.Notifications
              WHERE UserId = @UserId
              ORDER BY CreatedAt DESC");

        command.Parameters.AddWithValue("@UserId", userId);
        var table = await _db.ReadTableAsync(command);

        return table.AsEnumerable().Select(row => new NotificationModel
        {
            Id = row.Field<int>("Id"),
            Title = row.Field<string>("Title") ?? string.Empty,
            Message = row.Field<string>("Message") ?? string.Empty,
            NotificationType = row.Field<string>("NotificationType") ?? string.Empty,
            IsRead = row.Field<bool>("IsRead"),
            CreatedAt = row.Field<DateTime>("CreatedAt")
        }).ToList();
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        using var command = new SqlCommand("UPDATE dbo.Notifications SET IsRead = 1 WHERE Id = @Id");
        command.Parameters.AddWithValue("@Id", notificationId);
        await _db.ExecuteAsync(command);
    }
}
