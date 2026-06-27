using TaskManager.Domain.Entities;

namespace TaskManager.Application.Features.Tasks.DTOs;

public class UpdateUserTaskDto
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public UserTaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
}