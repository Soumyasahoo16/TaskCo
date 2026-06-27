namespace TaskCo.Tests.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCo.Infrastructure.Data;
using TaskCo.Infrastructure.Repositories;
using TaskCo.Tests.Helpers;

public sealed class ProjectRepositoryTests
{
    private static TaskCoDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TaskCoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TaskCoDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwnerMatches_ReturnsProject()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);
        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.SaveChangesAsync();

        var repo = new ProjectRepository(context);
        var result = await repo.GetByIdAsync(project.Id, user.Id);

        Assert.NotNull(result);
        Assert.Equal(project.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwnerMismatch_ReturnsNull()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);
        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.SaveChangesAsync();

        var repo = new ProjectRepository(context);
        var result = await repo.GetByIdAsync(project.Id, Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllByOwnerAsync_ReturnsOnlyOwnerProjects()
    {
        await using var context = CreateContext();
        var owner = TestDataFactory.CreateUser("owner@example.com");
        var other = TestDataFactory.CreateUser("other@example.com");
        var ownerProject = TestDataFactory.CreateProject(owner.Id);
        var otherProject = TestDataFactory.CreateProject(other.Id);

        await context.Users.AddRangeAsync(owner, other);
        await context.Projects.AddRangeAsync(ownerProject, otherProject);
        await context.SaveChangesAsync();

        var repo = new ProjectRepository(context);
        var results = await repo.GetAllByOwnerAsync(owner.Id);

        Assert.Single(results);
        Assert.Equal(ownerProject.Id, results[0].Id);
    }

    [Fact]
    public async Task DeleteAsync_RemovesProject()
    {
        await using var context = CreateContext();
        var user = TestDataFactory.CreateUser();
        var project = TestDataFactory.CreateProject(user.Id);
        await context.Users.AddAsync(user);
        await context.Projects.AddAsync(project);
        await context.SaveChangesAsync();

        var repo = new ProjectRepository(context);
        await repo.DeleteAsync(project);
        await repo.SaveChangesAsync();

        Assert.Empty(context.Projects);
    }
}
