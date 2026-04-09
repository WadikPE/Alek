namespace StudyApp.Data;

public static class AppConfiguration
{
    public static string ConnectionString { get; set; } =
        @"Server=DESKTOP-NTUB4M1;Database=StudyDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string StorageRoot => Path.Combine(AppContext.BaseDirectory, "Storage");

    public static void EnsureStorageFolders()
    {
        Directory.CreateDirectory(StorageRoot);
        Directory.CreateDirectory(Path.Combine(StorageRoot, "Assignments"));
        Directory.CreateDirectory(Path.Combine(StorageRoot, "Submissions"));
    }
}
