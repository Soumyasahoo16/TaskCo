namespace TaskCo.Tests.Helpers;

using TaskCo.Domain.Entities;
using TaskCo.Domain.Enums;

public static class TestDataFactory
{
    public static User CreateUser(string email = "test@example.com") => new()
    {
        Id = Guid.NewGuid(),
        Email = email,
        PasswordHash = "AQAAAAIAAYagAAAAEHashedForTests",
        CreatedAt = DateTime.UtcNow
    };

    public static Project CreateProject(Guid? ownerId = null) => new()
    {
        Id = Guid.NewGuid(),
        OwnerId = ownerId ?? Guid.NewGuid(),
        Name = "Test Project",
        CreatedAt = DateTime.UtcNow
    };

    public static TaskItem CreateTaskItem(Guid? projectId = null) => new()
    {
        Id = Guid.NewGuid(),
        ProjectId = projectId ?? Guid.NewGuid(),
        Title = "Test Task",
        Description = "Test description",
        Phase = TaskPhase.Todo,
        DueDate = DateTime.UtcNow.AddDays(7),
        CreatedAt = DateTime.UtcNow
    };
}
