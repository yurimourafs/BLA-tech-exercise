namespace TaskManager.Application.Features.Tasks.DTOs;

public class GetUserTasksResponseDto
{
    public IEnumerable<UserTaskDto> Tasks { get; set; } = new List<UserTaskDto>();
    public int TotalCount { get; set; }
}