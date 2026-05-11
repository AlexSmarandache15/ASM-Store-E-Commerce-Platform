using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;
using ECommerceAPI.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace ECommerceAPI.Tests;

/// <author>alex_smarandache</author>
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly IConfiguration _config;

    public AuthServiceTests()
    {
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"]      = "TestSecretKeyThatIsAtLeast32CharsLong!!",
                ["Jwt:Issuer"]   = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience"
            })
            .Build();
    }

    [Fact]
    public async Task Register_WithNewEmail_ReturnsAuthResponse()
    {
        // Arrange
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userRepoMock.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync(42);

        var service = new AuthService(_userRepoMock.Object, _config);
        var request = new RegisterRequest("Alice", "alice@example.com", "password123");

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Alice", result.Name);
        Assert.Equal("alice@example.com", result.Email);
        Assert.Equal(42, result.UserId);
        Assert.False(string.IsNullOrEmpty(result.Token));
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsNull()
    {
        // Arrange
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new User { Id = 1, Email = "existing@example.com" });

        var service = new AuthService(_userRepoMock.Object, _config);
        var request = new RegisterRequest("Bob", "existing@example.com", "password123");

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var hash = BCrypt.Net.BCrypt.HashPassword("correctpassword");
        _userRepoMock.Setup(r => r.GetByEmailAsync("user@example.com"))
            .ReturnsAsync(new User { Id = 5, Name = "UserName", Email = "user@example.com", PasswordHash = hash });

        var service = new AuthService(_userRepoMock.Object, _config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("user@example.com", "correctpassword"));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.UserId);
        Assert.False(string.IsNullOrEmpty(result.Token));
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsNull()
    {
        // Arrange
        var hash = BCrypt.Net.BCrypt.HashPassword("correctpassword");
        _userRepoMock.Setup(r => r.GetByEmailAsync("user@example.com"))
            .ReturnsAsync(new User { Id = 5, Name = "UserName", Email = "user@example.com", PasswordHash = hash });

        var service = new AuthService(_userRepoMock.Object, _config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("user@example.com", "wrongpassword"));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsNull()
    {
        // Arrange
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        var service = new AuthService(_userRepoMock.Object, _config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("nobody@example.com", "password"));

        // Assert
        Assert.Null(result);
    }
}
