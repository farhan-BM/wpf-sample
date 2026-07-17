using System.Windows;
using System.Windows.Controls;
using TaskManager.Wpf.Models;
using TaskManager.Wpf.ViewModels;

namespace TaskManager.Wpf.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        _viewModel.LoginSucceeded += OnLoginSucceeded;
    }

    private void OnLoginSucceeded(object? sender, AuthResponse response)
    {
        var mainWindow = new MainWindow(
            new ViewModels.MainViewModel(
                ((App)Application.Current).ApiService))
        {
            Owner = null
        };
        mainWindow.Show();
        Close();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = ((PasswordBox)sender).Password;
        }
    }
}
