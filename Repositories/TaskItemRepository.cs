using Microsoft.EntityFrameworkCore;
using Kalender2025.Data;
using Kalender2025.Entities;
using Kalender2025.Interfaces;

namespace Kalender2025.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksForUserAsync(string userId)
        {
            return await _context.TaskItems
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }


        public async Task<TaskItem?> GetTaskByIdAsync(int id, string userId)
        {
            return await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task AddTaskAsync(TaskItem taskItem, string userId)
        {
            taskItem.UserId = userId;
            _context.TaskItems.Add(taskItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskItem taskItem, string userId)
        {
            var existing = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == taskItem.Id && t.UserId == userId);

            if (existing == null) return;

            existing.Title = taskItem.Title;
            existing.Description = taskItem.Description;
            existing.DueDate = taskItem.DueDate;
            existing.Status = taskItem.Status;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id, string userId)
        {
            var taskItem = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (taskItem != null)
            {
                _context.TaskItems.Remove(taskItem);
                await _context.SaveChangesAsync();
            }
        }
    }
}
