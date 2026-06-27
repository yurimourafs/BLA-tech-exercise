namespace TaskManager.Application.Features.Tasks.DTOs;

public class CreateUserTaskDto
{
    public string UserId { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime? DueDate { get; set; }
}