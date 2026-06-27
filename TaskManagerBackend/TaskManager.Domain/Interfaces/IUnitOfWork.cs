using TaskManager.Domain.Interfaces;

namespace TaskManager.Domain.Interfaces;

public interface IUnitOfWork
{
    IUserTaskRepository UserTasks { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}