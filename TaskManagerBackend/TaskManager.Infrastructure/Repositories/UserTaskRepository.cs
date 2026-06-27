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

    public async Task<IEnumerable<UserTask>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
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