using System.Windows;
using FastClipboardNew.ViewModels;

namespace FastClipboardNew;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        var mainVm = new MainViewModel();

        var window = new MainWindow();
        window.Initialize(mainVm);
        window.Show();
    }
}
