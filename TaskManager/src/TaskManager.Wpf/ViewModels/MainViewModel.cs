using System.Collections.ObjectModel;
using System.Windows.Input;
using TaskManager.Wpf.Models;
using TaskManager.Wpf.Services;

namespace TaskManager.Wpf.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly ApiService _api;
    private string _username = string.Empty;
    private string? _errorMessage;
    private TaskItem? _selectedTask;
    private string _newTitle = string.Empty;
    private string? _newDescription;
    private DateTime? _newDueDate;
    private bool _isLoading;
    private bool _isLoggedIn;

    public MainViewModel(ApiService api)
    {
        _api = api;
        LoadTasksCommand = new RelayCommand(async _ => await LoadTasksAsync());
        AddTaskCommand = new RelayCommand(async _ => await AddTaskAsync());
        DeleteTaskCommand = new RelayCommand(async _ => await DeleteTaskAsync(), _ => SelectedTask != null);
        LogoutCommand = new RelayCommand(_ => Logout());
        SelectTaskCommand = new RelayCommand(param =>
        {
            if (param is TaskItem task)
                SelectedTask = task;
        });
    }

    public ObservableCollection<TaskItem> Tasks { get; } = [];

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value))
                OnPropertyChanged(nameof(IsTaskSelected));
        }
    }

    public bool IsTaskSelected => SelectedTask != null;

    public string NewTitle
    {
        get => _newTitle;
        set => SetProperty(ref _newTitle, value);
    }

    public string? NewDescription
    {
        get => _newDescription;
        set => SetProperty(ref _newDescription, value);
    }

    public DateTime? NewDueDate
    {
        get => _newDueDate;
        set => SetProperty(ref _newDueDate, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        set => SetProperty(ref _isLoggedIn, value);
    }

    public ICommand LoadTasksCommand { get; }
    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand SelectTaskCommand { get; }

    public async Task LoadTasksAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var tasks = await _api.GetTasksAsync();
            Tasks.Clear();
            foreach (var task in tasks)
                Tasks.Add(task);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load tasks: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle)) return;

        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var request = new CreateTaskRequest
            {
                Title = NewTitle,
                Description = NewDescription,
                DueDate = NewDueDate
            };

            var task = await _api.CreateTaskAsync(request);
            if (task != null)
            {
                Tasks.Insert(0, task);
                NewTitle = string.Empty;
                NewDescription = null;
                NewDueDate = null;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to add task: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task DeleteTaskAsync()
    {
        if (SelectedTask == null) return;

        IsLoading = true;
        ErrorMessage = null;
        try
        {
            await _api.DeleteTaskAsync(SelectedTask.Id);
            Tasks.Remove(SelectedTask);
            SelectedTask = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to delete task: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void Logout()
    {
        IsLoggedIn = false;
        Username = string.Empty;
        Tasks.Clear();
        SelectedTask = null;
    }
}

public class RelayCommand : ICommand
{
    private readonly Func<object?, Task>? _asyncExecute;
    private readonly Action<object?>? _syncExecute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _syncExecute = execute;
        _canExecute = canExecute;
    }

    public RelayCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
    {
        _asyncExecute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public async void Execute(object? parameter)
    {
        if (_asyncExecute != null)
            await _asyncExecute(parameter);
        else
            _syncExecute?.Invoke(parameter);
    }
}
