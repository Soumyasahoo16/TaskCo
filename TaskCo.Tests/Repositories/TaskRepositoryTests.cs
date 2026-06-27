namespace TaskCo.Tests.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCo.Domain.Enums;
using TaskCo.Infrastructure.Data;
using TaskCo.Infrastructure.Repositories;
using TaskCo.Tests.Helpers;

public sealed class TaskRepositoryTests
{
    private static TaskCoDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TaskCoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TaskCoDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwnerMatches_ReturnsTaskItem()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);
        var taskItem = TestDataFactory.CreateTaskItem(project.Id);
        taskItem.Project = project;

        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.TaskItems.AddAsync(taskItem);
        await context.SaveChangesAsync();

        var repo = new TaskRepository(context);
        var result = await repo.GetByIdAsync(taskItem.Id, user.Id);

        Assert.NotNull(result);
        Assert.Equal(taskItem.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwnerMismatch_ReturnsNull()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);
        var taskItem = TestDataFactory.CreateTaskItem(project.Id);
        taskItem.Project = project;

        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.TaskItems.AddAsync(taskItem);
        await context.SaveChangesAsync();

        var repo = new TaskRepository(context);
        var result = await repo.GetByIdAsync(taskItem.Id, Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByProjectAsync_WithPhaseFilter_ReturnsOnlyMatchingTasks()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);

        var todoTask = TestDataFactory.CreateTaskItem(project.Id);
        todoTask.Phase = TaskPhase.Todo;
        todoTask.Project = project;

        var doneTask = TestDataFactory.CreateTaskItem(project.Id);
        doneTask.Phase = TaskPhase.Done;
        doneTask.Project = project;

        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.TaskItems.AddRangeAsync(todoTask, doneTask);
        await context.SaveChangesAsync();

        var repo = new TaskRepository(context);
        var results = await repo.GetByProjectAsync(project.Id, user.Id, TaskPhase.Todo);

        Assert.Single(results);
        Assert.Equal(TaskPhase.Todo, results[0].Phase);
    }
}
