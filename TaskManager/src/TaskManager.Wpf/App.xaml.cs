using System.Windows;
using TaskManager.Wpf.Services;
using TaskManager.Wpf.ViewModels;
using TaskManager.Wpf.Views;

namespace TaskManager.Wpf;

public partial class App : Application
{
    public ApiService ApiService { get; } = new();

    private void OnStartup(object sender, StartupEventArgs e)
    {
        var loginVm = new LoginViewModel(ApiService);
        var loginWindow = new LoginWindow(loginVm);
        loginWindow.Show();
    }
}
