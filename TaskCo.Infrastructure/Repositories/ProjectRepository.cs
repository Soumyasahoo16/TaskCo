namespace TaskCo.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Data;

public sealed class ProjectRepository : IProjectRepository
{
    private readonly TaskCoDbContext _dbContext;

    public ProjectRepository(TaskCoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Project?> GetByIdAsync(Guid id, Guid ownerId)
        => await _dbContext.Projects
            .Where(p => p.Id == id && p.OwnerId == ownerId)
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<Project>> GetAllByOwnerAsync(Guid ownerId)
        => await _dbContext.Projects
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Project project)
        => await _dbContext.Projects.AddAsync(project);

    public async Task DeleteAsync(Project project)
    {
        _dbContext.Projects.Remove(project);
        await System.Threading.Tasks.Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
        => await _dbContext.SaveChangesAsync();
}
