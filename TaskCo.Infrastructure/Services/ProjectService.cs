namespace TaskCo.Infrastructure.Services;

using TaskCo.Application.DTOs.Projects;
using TaskCo.Application.Services;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Interfaces;

public sealed class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request, Guid ownerId)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = request.Name,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveChangesAsync();

        return MapToResponse(project);
    }

    public async Task<IReadOnlyList<ProjectResponse>> GetProjectsAsync(Guid ownerId)
    {
        var projects = await _projectRepository.GetAllByOwnerAsync(ownerId);
        return projects.Select(MapToResponse).ToList();
    }

    public async Task<ProjectResponse?> GetProjectAsync(Guid id, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(id, ownerId);
        return project is null ? null : MapToResponse(project);
    }

    public async Task<bool> DeleteProjectAsync(Guid id, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(id, ownerId);
        if (project is null)
            return false;

        await _projectRepository.DeleteAsync(project);
        await _projectRepository.SaveChangesAsync();
        return true;
    }

    private static ProjectResponse MapToResponse(Project project)
        => new(project.Id, project.Name, project.CreatedAt);
}
