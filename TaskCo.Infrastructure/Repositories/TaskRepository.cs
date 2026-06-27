namespace TaskCo.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Enums;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Data;

public sealed class TaskRepository : ITaskRepository
{
    private readonly TaskCoDbContext _dbContext;

    public TaskRepository(TaskCoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, Guid ownerId)
        => await _dbContext.TaskItems
            .Include(t => t.Project)
            .Where(t => t.Id == id && t.Project.OwnerId == ownerId)
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<TaskItem>> GetByProjectAsync(Guid projectId, Guid ownerId, TaskPhase? phase)
    {
        var query = _dbContext.TaskItems
            .Include(t => t.Project)
            .Where(t => t.ProjectId == projectId && t.Project.OwnerId == ownerId);

        if (phase.HasValue)
            query = query.Where(t => t.Phase == phase.Value);

        return await query.OrderBy(t => t.CreatedAt).ToListAsync();
    }

    public async Task AddAsync(TaskItem taskItem)
        => await _dbContext.TaskItems.AddAsync(taskItem);

    public async Task SaveChangesAsync()
        => await _dbContext.SaveChangesAsync();
}
