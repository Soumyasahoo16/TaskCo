namespace TaskCo.Infrastructure.Services;

using TaskCo.Application.DTOs.Tasks;
using TaskCo.Application.Services;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Enums;
using TaskCo.Domain.Interfaces;

public sealed class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;

    public TaskService(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<TaskResponse> CreateTaskAsync(Guid projectId, CreateTaskRequest request, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, ownerId)
            ?? throw new InvalidOperationException("Project not found.");

        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            ProjectId = project.Id,
            Title = request.Title,
            Description = request.Description,
            Phase = request.Phase,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(taskItem);
        await _taskRepository.SaveChangesAsync();

        return MapToResponse(taskItem);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetTasksAsync(Guid projectId, Guid ownerId, TaskPhase? phase)
    {
        var tasks = await _taskRepository.GetByProjectAsync(projectId, ownerId, phase);
        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponse?> GetTaskAsync(Guid id, Guid ownerId)
    {
        var taskItem = await _taskRepository.GetByIdAsync(id, ownerId);
        return taskItem is null ? null : MapToResponse(taskItem);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid ownerId)
    {
        var taskItem = await _taskRepository.GetByIdAsync(id, ownerId);
        if (taskItem is null)
            return null;

        taskItem.Title = request.Title;
        taskItem.Description = request.Description;
        taskItem.Phase = request.Phase;
        taskItem.DueDate = request.DueDate;

        await _taskRepository.SaveChangesAsync();
        return MapToResponse(taskItem);
    }

    public async Task<TaskResponse?> PatchPhaseAsync(Guid id, PatchPhaseRequest request, Guid ownerId)
    {
        var taskItem = await _taskRepository.GetByIdAsync(id, ownerId);
        if (taskItem is null)
            return null;

        taskItem.Phase = request.Phase;
        await _taskRepository.SaveChangesAsync();
        return MapToResponse(taskItem);
    }

    private static TaskResponse MapToResponse(TaskItem t)
        => new(t.Id, t.ProjectId, t.Title, t.Description, t.Phase, t.DueDate, t.CreatedAt);
}
