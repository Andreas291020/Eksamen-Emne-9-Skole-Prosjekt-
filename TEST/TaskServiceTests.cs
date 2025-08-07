using Kalender2025.Entities;
using Kalender2025.Interfaces;

namespace Kalender2025.TEST;

public class FakeTaskItemRepository : ITaskItemRepository
{
    private readonly List<TaskItem> _tasks = new();

    public Task<IEnumerable<TaskItem>> GetAllTasksForUserAsync(string userId)
    {
        return Task.FromResult(_tasks.Where(t => t.UserId == userId).AsEnumerable());
    }

    public Task<TaskItem?> GetTaskByIdAsync(int id, string userId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
        return Task.FromResult(task);
    }

    public Task AddTaskAsync(TaskItem taskItem, string userId)
    {
        taskItem.UserId = userId;
        taskItem.Id = _tasks.Count + 1;
        _tasks.Add(taskItem);
        return Task.CompletedTask;
    }

    public Task UpdateTaskAsync(TaskItem taskItem, string userId)
    {
        var index = _tasks.FindIndex(t => t.Id == taskItem.Id && t.UserId == userId);
        if (index != -1)
        {
            _tasks[index] = taskItem;
        }
        return Task.CompletedTask;
    }

    public Task DeleteTaskAsync(int id, string userId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
        if (task != null)
        {
            _tasks.Remove(task);
        }
        return Task.CompletedTask;
    }
}