using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface IUserTaskRepository
{
    Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<UserTask> Items, int TotalCount)> GetPagedByUserIdAsync(
        string userId,
        int pageNumber,
        int pageSize,
        string? title = null,
        string? fromDate = null,
        string? toDate = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(UserTask task, CancellationToken cancellationToken = default);
    Task UpdateAsync(UserTask task, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}