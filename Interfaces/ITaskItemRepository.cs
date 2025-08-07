using Kalender2025.Entities;

namespace Kalender2025.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<IEnumerable<TaskItem>> GetAllTasksForUserAsync(string userId);
        Task<TaskItem?> GetTaskByIdAsync(int id, string userId);
        Task AddTaskAsync(TaskItem taskItem, string userId);
        Task UpdateTaskAsync(TaskItem taskItem, string userId);
        Task DeleteTaskAsync(int id, string userId);
    }
}