using Kalender2025.Entities;
using Kalender2025.Interfaces;

namespace Kalender2025.Services
{
    public class TaskService
    {
        private readonly ITaskItemRepository _taskRepository;

        public TaskService(ITaskItemRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public Task<IEnumerable<TaskItem>> GetAllTasksForUserAsync(string userId)
        {
            return _taskRepository.GetAllTasksForUserAsync(userId);
        }

        public Task<TaskItem?> GetTaskByIdAsync(int id, string userId)
        {
            return _taskRepository.GetTaskByIdAsync(id, userId);
        }

        public Task AddTaskAsync(TaskItem taskItem, string userId)
        {
            return _taskRepository.AddTaskAsync(taskItem, userId);
        }

        public Task UpdateTaskAsync(TaskItem taskItem, string userId)   
        {
            return _taskRepository.UpdateTaskAsync(taskItem, userId);
        }

        public Task DeleteTaskAsync(int id, string userId)
        {
            return _taskRepository.DeleteTaskAsync(id, userId);
        }
    }
}