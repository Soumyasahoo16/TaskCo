namespace TaskCo.Tests.Services;

using Microsoft.AspNetCore.Identity;
using Moq;
using TaskCo.Application.DTOs.Auth;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Services;
using TaskCo.Tests.Helpers;

public sealed class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;
    private readonly Mock<JwtTokenService> _jwtTokenServiceMock;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher<User>>();
        _jwtTokenServiceMock = new Mock<JwtTokenService>(Mock.Of<Microsoft.Extensions.Configuration.IConfiguration>());

        _sut = new AuthService(
            _userRepositoryMock.Object,
            _passwordHasherMock.Object,
            _jwtTokenServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsNull()
    {
        _userRepositoryMock.Setup(r => r.ExistsAsync("taken@example.com")).ReturnsAsync(true);

        var result = await _sut.RegisterAsync(new RegisterRequest { Email = "taken@example.com", Password = "password123" });

        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsNew_ReturnsAuthResponse()
    {
        _userRepositoryMock.Setup(r => r.ExistsAsync("new@example.com")).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(System.Threading.Tasks.Task.CompletedTask);
        _userRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);
        _passwordHasherMock.Setup(h => h.HashPassword(It.IsAny<User>(), It.IsAny<string>())).Returns("hashed");
        _jwtTokenServiceMock.Setup(j => j.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>())).Returns("token");

        var result = await _sut.RegisterAsync(new RegisterRequest { Email = "new@example.com", Password = "password123" });

        Assert.NotNull(result);
        Assert.Equal("token", result.Token);
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ReturnsNull()
    {
        _userRepositoryMock.Setup(r => r.GetByEmailAsync("nobody@example.com")).ReturnsAsync((User?)null);

        var result = await _sut.LoginAsync(new LoginRequest { Email = "nobody@example.com", Password = "password" });

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordWrong_ReturnsNull()
    {
        var user = TestDataFactory.CreateUser();
        _userRepositoryMock.Setup(r => r.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        _passwordHasherMock
            .Setup(h => h.VerifyHashedPassword(user, user.PasswordHash, "wrongpassword"))
            .Returns(PasswordVerificationResult.Failed);

        var result = await _sut.LoginAsync(new LoginRequest { Email = user.Email, Password = "wrongpassword" });

        Assert.Null(result);
    }
}
