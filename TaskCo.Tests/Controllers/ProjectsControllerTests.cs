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

public sealed class ProjectsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProjectsControllerTests(WebApplicationFactory<Program> factory)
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
        var token = TestJwtFactory.GenerateToken(userId);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task GetProjects_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("api/v1/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateProject_ValidRequest_Returns201()
    {
        var client = CreateAuthenticatedClient(Guid.NewGuid());

        var response = await client.PostAsJsonAsync("api/v1/projects", new { Name = "My Project" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("My Project", body.GetProperty("data").GetProperty("name").GetString());
    }

    [Fact]
    public async Task GetProjects_ReturnsOnlyOwnProjects()
    {
        var ownerA = Guid.NewGuid();
        var ownerB = Guid.NewGuid();

        var clientA = CreateAuthenticatedClient(ownerA);
        var clientB = CreateAuthenticatedClient(ownerB);

        await clientA.PostAsJsonAsync("api/v1/projects", new { Name = "A's Project" });
        await clientB.PostAsJsonAsync("api/v1/projects", new { Name = "B's Project" });

        var response = await clientA.GetFromJsonAsync<JsonElement>("api/v1/projects");
        var items = response.GetProperty("data").EnumerateArray().ToList();

        Assert.Single(items);
        Assert.Equal("A's Project", items[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task DeleteProject_WhenNotOwner_Returns404()
    {
        var ownerA = Guid.NewGuid();
        var ownerB = Guid.NewGuid();
        var clientA = CreateAuthenticatedClient(ownerA);
        var clientB = CreateAuthenticatedClient(ownerB);

        var createResponse = await clientA.PostAsJsonAsync("api/v1/projects", new { Name = "A's Project" });
        var body = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var projectId = body.GetProperty("data").GetProperty("id").GetString();

        var deleteResponse = await clientB.DeleteAsync($"api/v1/projects/{projectId}");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }
}
