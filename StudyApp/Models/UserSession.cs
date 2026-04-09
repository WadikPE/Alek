namespace StudyApp.Models;

public sealed class UserSession
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;
    public UserRole Role { get; init; }
}
