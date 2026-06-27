namespace TaskCo.Application.DTOs.Tasks;

using TaskCo.Domain.Enums;

public sealed class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPhase Phase { get; set; } = TaskPhase.Todo;
    public DateTime? DueDate { get; set; }
}
