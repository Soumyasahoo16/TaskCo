namespace TaskCo.Tests.Controllers;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskCo.Infrastructure.Data;
using TaskCo.Tests.Helpers;

public sealed class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<TaskCoDbContext>));
                if (descriptor is not null) services.Remove(descriptor);

                services.AddDbContext<TaskCoDbContext>(options =>
                    options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            });
            builder.UseSetting("Jwt:Key", TestJwtFactory.TestKey);
            builder.UseSetting("Jwt:Issuer", TestJwtFactory.TestIssuer);
            builder.UseSetting("Jwt:Audience", TestJwtFactory.TestAudience);
        });
    }

    private HttpClient CreateAuthenticatedClient(Guid userId)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwtFactory.GenerateToken(userId));
        return client;
    }

    [Fact]
    public async Task CreateTask_ThenGetTask_ReturnsCorrectData()
    {
        var ownerId = Guid.NewGuid();
        var client = CreateAuthenticatedClient(ownerId);

        var projectResp = await client.PostAsJsonAsync("api/v1/projects", new { Name = "P" });
        var projectBody = await projectResp.Content.ReadFromJsonAsync<JsonElement>();
        var projectId = projectBody.GetProperty("data").GetProperty("id").GetString();

        var taskResp = await client.PostAsJsonAsync($"api/v1/projects/{projectId}/tasks", new
        {
            Title = "My Task",
            Phase = 0
        });
        Assert.Equal(HttpStatusCode.Created, taskResp.StatusCode);

        var taskBody = await taskResp.Content.ReadFromJsonAsync<JsonElement>();
        var taskId = taskBody.GetProperty("data").GetProperty("id").GetString();

        var getResp = await client.GetFromJsonAsync<JsonElement>($"api/v1/tasks/{taskId}");
        Assert.Equal("My Task", getResp.GetProperty("data").GetProperty("title").GetString());
    }

    [Fact]
    public async Task PatchPhase_UpdatesPhaseCorrectly()
    {
        var ownerId = Guid.NewGuid();
        var client = CreateAuthenticatedClient(ownerId);

        var projectResp = await client.PostAsJsonAsync("api/v1/projects", new { Name = "P" });
        var projectBody = await projectResp.Content.ReadFromJsonAsync<JsonElement>();
        var projectId = projectBody.GetProperty("data").GetProperty("id").GetString();

        var taskResp = await client.PostAsJsonAsync($"api/v1/projects/{projectId}/tasks", new { Title = "T", Phase = 0 });
        var taskBody = await taskResp.Content.ReadFromJsonAsync<JsonElement>();
        var taskId = taskBody.GetProperty("data").GetProperty("id").GetString();

        var patchResp = await client.PatchAsJsonAsync($"api/v1/tasks/{taskId}/phase", new { Phase = 2 });
        Assert.Equal(HttpStatusCode.OK, patchResp.StatusCode);

        var patchBody = await patchResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Done", patchBody.GetProperty("data").GetProperty("phase").GetString());
    }

    [Fact]
    public async Task GetTask_WhenNotOwner_Returns404()
    {
        var ownerA = Guid.NewGuid();
        var ownerB = Guid.NewGuid();
        var clientA = CreateAuthenticatedClient(ownerA);
        var clientB = CreateAuthenticatedClient(ownerB);

        var projectResp = await clientA.PostAsJsonAsync("api/v1/projects", new { Name = "P" });
        var projectBody = await projectResp.Content.ReadFromJsonAsync<JsonElement>();
        var projectId = projectBody.GetProperty("data").GetProperty("id").GetString();

        var taskResp = await clientA.PostAsJsonAsync($"api/v1/projects/{projectId}/tasks", new { Title = "T", Phase = 0 });
        var taskBody = await taskResp.Content.ReadFromJsonAsync<JsonElement>();
        var taskId = taskBody.GetProperty("data").GetProperty("id").GetString();

        var getResp = await clientB.GetAsync($"api/v1/tasks/{taskId}");
        Assert.Equal(HttpStatusCode.NotFound, getResp.StatusCode);
    }
}
