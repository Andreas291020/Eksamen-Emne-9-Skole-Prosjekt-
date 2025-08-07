using Kalender2025.DTO;

namespace Kalender2025.Services;

public class TaskApiService
{
    private readonly HttpClient _httpClient;

    public TaskApiService(IHttpClientFactory factory, IHttpContextAccessor accessor)
    {
        var client = factory.CreateClient();
        var context = accessor.HttpContext;

        if (context != null &&
            context.Request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            client.DefaultRequestHeaders.Add("Cookie", cookieHeader.ToString());
        }

        client.BaseAddress = new Uri("https://localhost:5001/");
        _httpClient = client;
    }

    public async Task<IEnumerable<TaskItemDTO>> GetAllTasksForCurrentUserAsync()
    {
        var response = await _httpClient.GetAsync("api/TaskItems");
        response.EnsureSuccessStatusCode();
        var tasks = await response.Content.ReadFromJsonAsync<IEnumerable<TaskItemDTO>>();
        return tasks ?? Enumerable.Empty<TaskItemDTO>();
    }

    public async Task<TaskItemDTO> CreateTaskAsync(TaskItemDTO task)
    {
        var response = await _httpClient.PostAsJsonAsync("api/TaskItems", task);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItemDTO>() ?? new TaskItemDTO();
    }

    public async Task UpdateTaskAsync(TaskItemDTO task)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/TaskItems/{task.Id}", task);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTaskAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/TaskItems/{id}");
        response.EnsureSuccessStatusCode();
    }
}