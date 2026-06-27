namespace TaskCo.Application.Services;

using TaskCo.Application.DTOs.Tasks;
using TaskCo.Domain.Enums;

public interface ITaskService
{
    Task<TaskResponse> CreateTaskAsync(Guid projectId, CreateTaskRequest request, Guid ownerId);
    Task<IReadOnlyList<TaskResponse>> GetTasksAsync(Guid projectId, Guid ownerId, TaskPhase? phase);
    Task<TaskResponse?> GetTaskAsync(Guid id, Guid ownerId);
    Task<TaskResponse?> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid ownerId);
    Task<TaskResponse?> PatchPhaseAsync(Guid id, PatchPhaseRequest request, Guid ownerId);
}
