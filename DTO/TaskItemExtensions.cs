using Kalender2025.Entities;

namespace Kalender2025.DTO;

public static class TaskItemExtensions
{
    public static TaskItemDTO ToDto(this TaskItem entity)
    {
        return new TaskItemDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate,
            Status = entity.Status
        };
    }

    public static TaskItem ToEntity(this TaskItemDTO dto, string userId)
    {
        return new TaskItem
        {
            Id = dto.Id,
            Name = dto.Name,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = dto.Status,
            UserId = userId
        };
    }
}