namespace TaskCo.Application.Services;

using TaskCo.Application.DTOs.Projects;

public interface IProjectService
{
    Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request, Guid ownerId);
    Task<IReadOnlyList<ProjectResponse>> GetProjectsAsync(Guid ownerId);
    Task<ProjectResponse?> GetProjectAsync(Guid id, Guid ownerId);
    Task<bool> DeleteProjectAsync(Guid id, Guid ownerId);
}
