namespace TaskCo.Domain.Interfaces;

using TaskCo.Domain.Entities;
using TaskCo.Domain.Enums;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, Guid ownerId);
    Task<IReadOnlyList<TaskItem>> GetByProjectAsync(Guid projectId, Guid ownerId, TaskPhase? phase);
    Task AddAsync(TaskItem taskItem);
    Task SaveChangesAsync();
}
