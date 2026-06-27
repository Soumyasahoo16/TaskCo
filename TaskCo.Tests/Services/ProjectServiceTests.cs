namespace TaskCo.Tests.Services;

using Moq;
using TaskCo.Application.DTOs.Projects;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Services;
using TaskCo.Tests.Helpers;

public sealed class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly ProjectService _sut;

    public ProjectServiceTests()
    {
        _projectRepositoryMock = new Mock<IProjectRepository>();
        _sut = new ProjectService(_projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateProjectAsync_ValidRequest_ReturnsProjectResponse()
    {
        var ownerId = Guid.NewGuid();
        _projectRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Project>())).Returns(System.Threading.Tasks.Task.CompletedTask);
        _projectRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

        var result = await _sut.CreateProjectAsync(new CreateProjectRequest { Name = "Test Project" }, ownerId);

        Assert.NotNull(result);
        Assert.Equal("Test Project", result.Name);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task GetProjectAsync_WhenOwnerMismatch_ReturnsNull()
    {
        var id = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(id, ownerId)).ReturnsAsync((Project?)null);

        var result = await _sut.GetProjectAsync(id, ownerId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetProjectAsync_WhenOwnerMatches_ReturnsProjectResponse()
    {
        var project = TestDataFactory.CreateProject();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(project.Id, project.OwnerId)).ReturnsAsync(project);

        var result = await _sut.GetProjectAsync(project.Id, project.OwnerId);

        Assert.NotNull(result);
        Assert.Equal(project.Id, result.Id);
        Assert.Equal(project.Name, result.Name);
    }

    [Fact]
    public async Task DeleteProjectAsync_WhenProjectExists_ReturnsTrue()
    {
        var project = TestDataFactory.CreateProject();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(project.Id, project.OwnerId)).ReturnsAsync(project);
        _projectRepositoryMock.Setup(r => r.DeleteAsync(project)).Returns(System.Threading.Tasks.Task.CompletedTask);
        _projectRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

        var result = await _sut.DeleteProjectAsync(project.Id, project.OwnerId);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteProjectAsync_WhenProjectNotFound_ReturnsFalse()
    {
        var id = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        _projectRepositoryMock.Setup(r => r.GetByIdAsync(id, ownerId)).ReturnsAsync((Project?)null);

        var result = await _sut.DeleteProjectAsync(id, ownerId);

        Assert.False(result);
    }
}
