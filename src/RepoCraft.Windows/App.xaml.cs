using System.Windows;

namespace RepoCraft.Windows;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        var mainWindow = new Views.MainWindow();
        mainWindow.Show();
    }
}
