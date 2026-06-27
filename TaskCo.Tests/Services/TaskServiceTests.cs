namespace TaskCo.Tests.Services;

using Moq;
using TaskCo.Application.DTOs.Tasks;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Enums;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Services;
using TaskCo.Tests.Helpers;

public sealed class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly TaskService _sut;

    public TaskServiceTests()
    {
        _taskRepositoryMock = new Mock<ITaskRepository>();
        _projectRepositoryMock = new Mock<IProjectRepository>();
        _sut = new TaskService(_taskRepositoryMock.Object, _projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_WhenProjectNotFound_ThrowsInvalidOperationException()
    {
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(projectId, ownerId)).ReturnsAsync((Project?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _sut.CreateTaskAsync(projectId, new CreateTaskRequest { Title = "T" }, ownerId));
    }

    [Fact]
    public async Task CreateTaskAsync_WhenProjectExists_ReturnsTaskResponse()
    {
        var project = TestDataFactory.CreateProject();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(project.Id, project.OwnerId)).ReturnsAsync(project);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>())).Returns(System.Threading.Tasks.Task.CompletedTask);
        _taskRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

        var result = await _sut.CreateTaskAsync(project.Id, new CreateTaskRequest { Title = "New Task" }, project.OwnerId);

        Assert.NotNull(result);
        Assert.Equal("New Task", result.Title);
        Assert.Equal(TaskPhase.Todo, result.Phase);
    }

    [Fact]
    public async Task GetTaskAsync_WhenTaskNotFound_ReturnsNull()
    {
        var id = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        _taskRepositoryMock.Setup(r => r.GetByIdAsync(id, ownerId)).ReturnsAsync((TaskItem?)null);

        var result = await _sut.GetTaskAsync(id, ownerId);

        Assert.Null(result);
    }

    [Fact]
    public async Task PatchPhaseAsync_WhenTaskExists_UpdatesPhaseAndReturnsResponse()
    {
        var project = TestDataFactory.CreateProject();
        var taskItem = TestDataFactory.CreateTaskItem(project.Id);
        taskItem.Project = project;

        _taskRepositoryMock.Setup(r => r.GetByIdAsync(taskItem.Id, project.OwnerId)).ReturnsAsync(taskItem);
        _taskRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

        var result = await _sut.PatchPhaseAsync(taskItem.Id, new PatchPhaseRequest { Phase = TaskPhase.Done }, project.OwnerId);

        Assert.NotNull(result);
        Assert.Equal(TaskPhase.Done, result.Phase);
    }
}
