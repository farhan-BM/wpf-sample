using System.Windows.Input;
using TaskManager.Wpf.Models;
using TaskManager.Wpf.Services;

namespace TaskManager.Wpf.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly ApiService _api;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _email = string.Empty;
    private string? _errorMessage;
    private bool _isRegisterMode;
    private bool _isLoading;

    public event EventHandler<AuthResponse>? LoginSucceeded;

    public LoginViewModel(ApiService api)
    {
        _api = api;
        LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => CanSubmit);
        ToggleModeCommand = new RelayCommand(_ => IsRegisterMode = !IsRegisterMode);
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsRegisterMode
    {
        get => _isRegisterMode;
        set
        {
            if (SetProperty(ref _isRegisterMode, value))
                OnPropertyChanged(nameof(SubmitText));
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string SubmitText => IsRegisterMode ? "Register" : "Login";
    public bool CanSubmit => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    public ICommand LoginCommand { get; }
    public ICommand ToggleModeCommand { get; }

    private async Task LoginAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            AuthResponse? result;
            if (IsRegisterMode)
            {
                result = await _api.RegisterAsync(new RegisterRequest
                {
                    Username = Username,
                    Email = Email,
                    Password = Password
                });
            }
            else
            {
                result = await _api.LoginAsync(new LoginRequest
                {
                    Username = Username,
                    Password = Password
                });
            }

            if (result != null)
            {
                _api.SetToken(result.Token);
                LoginSucceeded?.Invoke(this, result);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Authentication failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
