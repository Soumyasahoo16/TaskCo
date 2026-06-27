namespace TaskCo.Domain.Interfaces;

using TaskCo.Domain.Entities;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, Guid ownerId);
    Task<IReadOnlyList<Project>> GetAllByOwnerAsync(Guid ownerId);
    Task AddAsync(Project project);
    Task DeleteAsync(Project project);
    Task SaveChangesAsync();
}
