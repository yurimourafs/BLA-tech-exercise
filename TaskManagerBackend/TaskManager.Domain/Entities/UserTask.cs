namespace TaskManager.Domain.Entities;

public class UserTask
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public UserTaskStatus Status { get; set; } = UserTaskStatus.Todo;
    public DateTime? DueDate { get; set; }
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}