using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface IUserTaskRepository
{
    Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserTask>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(UserTask task, CancellationToken cancellationToken = default);
    Task UpdateAsync(UserTask task, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}