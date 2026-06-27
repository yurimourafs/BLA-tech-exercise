using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class UserTaskRepository : IUserTaskRepository
{
    private readonly ApplicationDbContext _context;

    public UserTaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UserTasks
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<UserTask> Items, int TotalCount)> GetPagedByUserIdAsync(
    string userId,
    int pageNumber,
    int pageSize,
    string? title = null,
    string? fromDate = null,
    string? toDate = null,
    CancellationToken cancellationToken = default)
    {
        var query = _context.UserTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(t => t.Title.Contains(title));
        }

        if (!string.IsNullOrWhiteSpace(fromDate) && DateTime.TryParse(fromDate, out var parsedFrom))
        {
            query = query.Where(t => t.DueDate >= parsedFrom.Date);
        }

        if (!string.IsNullOrWhiteSpace(toDate) && DateTime.TryParse(toDate, out var parsedTo))
        {
            query = query.Where(t => t.DueDate <= parsedTo.Date);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        await _context.UserTasks.AddAsync(task, cancellationToken);
    }

    public async Task UpdateAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        _context.UserTasks.Update(task);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await GetByIdAsync(id, cancellationToken);
        if (task != null)
        {
            _context.UserTasks.Remove(task);
        }
    }
}