using StudyApp.Data;

namespace StudyApp.Services;

public static class ServiceRegistry
{
    private static readonly DbManager Db = new();

    public static AuthService Auth { get; } = new(Db);
    public static CourseService Courses { get; } = new(Db);
    public static AssignmentService Assignments { get; } = new(Db);
    public static DashboardService Dashboard { get; } = new(Db);
    public static AnalyticsService Analytics { get; } = new(Db);
    public static NotificationService Notifications { get; } = new(Db);
}
