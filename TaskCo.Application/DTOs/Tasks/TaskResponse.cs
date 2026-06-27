namespace TaskCo.Application.DTOs.Tasks;

using TaskCo.Domain.Enums;

public sealed record TaskResponse(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    TaskPhase Phase,
    DateTime? DueDate,
    DateTime CreatedAt);
