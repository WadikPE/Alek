using StudyApp.Data;
using StudyApp.Forms;

namespace StudyApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        AppConfiguration.EnsureStorageFolders();
        Application.Run(new LoginForm());
    }
}
