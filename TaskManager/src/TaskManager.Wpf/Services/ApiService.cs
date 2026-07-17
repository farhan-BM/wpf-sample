using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManager.Wpf.Models;

namespace TaskManager.Wpf.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private string? _token;

    public ApiService()
    {
        _http = new HttpClient { BaseAddress = new Uri("http://localhost:5201/api/") };
    }

    public void SetToken(string token)
    {
        _token = token;
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("auth/login", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("auth/register", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<List<TaskItem>> GetTasksAsync()
    {
        return await _http.GetFromJsonAsync<List<TaskItem>>("tasks") ?? [];
    }

    public async Task<TaskItem?> GetTaskAsync(int id)
    {
        return await _http.GetFromJsonAsync<TaskItem>($"tasks/{id}");
    }

    public async Task<TaskItem?> CreateTaskAsync(CreateTaskRequest request)
    {
        var response = await _http.PostAsJsonAsync("tasks", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItem>();
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var response = await _http.PutAsJsonAsync($"tasks/{id}", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItem>();
    }

    public async Task DeleteTaskAsync(int id)
    {
        var response = await _http.DeleteAsync($"tasks/{id}");
        response.EnsureSuccessStatusCode();
    }
}
