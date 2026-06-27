namespace TaskCo.Application.DTOs.Projects;

public sealed record ProjectResponse(Guid Id, string Name, DateTime CreatedAt);
