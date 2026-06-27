namespace TaskCo.Tests.Controllers;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskCo.Infrastructure.Data;

public sealed class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthControllerTests(WebApplicationFactory<Program> factory)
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
            builder.UseSetting("Jwt:Key", "TaskCoTestSecretKeyAtLeast32Characters!");
            builder.UseSetting("Jwt:Issuer", "TaskCo.Tests");
            builder.UseSetting("Jwt:Audience", "TaskCo.Tests");
        });
    }

    [Fact]
    public async Task Register_WithValidRequest_Returns201WithToken()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/v1/auth/register", new
        {
            Email = $"user_{Guid.NewGuid()}@example.com",
            Password = "SecurePass123!"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("data").GetProperty("token").GetString()?.Length > 0);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Returns409Conflict()
    {
        var client = _factory.CreateClient();
        var email = $"dup_{Guid.NewGuid()}@example.com";
        var payload = new { Email = email, Password = "SecurePass123!" };

        await client.PostAsJsonAsync("api/v1/auth/register", payload);
        var second = await client.PostAsJsonAsync("api/v1/auth/register", payload);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/v1/auth/login", new
        {
            Email = "nobody@example.com",
            Password = "wrongpassword"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_Returns400ValidationError()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/v1/auth/register", new
        {
            Email = "not-an-email",
            Password = "SecurePass123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("error").GetProperty("code").GetString());
    }
}
