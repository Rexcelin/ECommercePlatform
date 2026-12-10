using ECommercePlatform.Api.Features.Auth;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace ECommercePlatform.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_HashesPasswordAndAlwaysCreatesCustomer()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetByNormalizedEmailAsync("CUSTOMER@EXAMPLE.COM", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        User? savedUser = null;
        repository.Setup(repo => repo.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((user, _) =>
            {
                user.UserId = 42;
                savedUser = user;
            })
            .Returns(Task.CompletedTask);
        var tokens = new Mock<IJwtTokenService>();
        tokens.Setup(service => service.CreateToken(It.IsAny<User>()))
            .Returns(new IssuedJwtToken("test-token", DateTime.UtcNow.AddMinutes(15)));
        var passwordHasher = new PasswordHasher<User>();
        var service = new AuthService(repository.Object, passwordHasher, tokens.Object);

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Name = " Customer ",
            Email = "Customer@Example.com ",
            Password = "a-long-test-password"
        });

        Assert.True(result.Succeeded);
        Assert.NotNull(savedUser);
        Assert.Equal("Customer", savedUser.Name);
        Assert.Equal("Customer@Example.com", savedUser.Email);
        Assert.Equal("CUSTOMER@EXAMPLE.COM", savedUser.NormalizedEmail);
        Assert.Equal(UserRoles.Customer, savedUser.Role);
        Assert.NotEqual("a-long-test-password", savedUser.PasswordHash);
        Assert.Equal(PasswordVerificationResult.Success,
            passwordHasher.VerifyHashedPassword(savedUser, savedUser.PasswordHash, "a-long-test-password"));
        Assert.Equal(42, result.Value!.User.UserId);
    }

    [Fact]
    public async Task RegisterAsync_RejectsDuplicateNormalizedEmail()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetByNormalizedEmailAsync("CUSTOMER@EXAMPLE.COM", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { UserId = 7, NormalizedEmail = "CUSTOMER@EXAMPLE.COM" });
        var tokens = new Mock<IJwtTokenService>();
        var service = new AuthService(repository.Object, new PasswordHasher<User>(), tokens.Object);

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Name = "Customer",
            Email = "customer@example.com",
            Password = "a-long-test-password"
        });

        Assert.Equal(AuthError.Conflict, result.Error);
        repository.Verify(repo => repo.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        tokens.Verify(tokenService => tokenService.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_RejectsInvalidEmailAndPassword()
    {
        var repository = new Mock<IUserRepository>();
        var service = new AuthService(repository.Object, new PasswordHasher<User>(), new Mock<IJwtTokenService>().Object);

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Name = "Customer",
            Email = "not-an-email",
            Password = "short"
        });

        Assert.Equal(AuthError.InvalidRequest, result.Error);
        repository.Verify(repo => repo.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ReturnsTokenForValidCredentials()
    {
        var passwordHasher = new PasswordHasher<User>();
        var user = new User
        {
            UserId = 5,
            Name = "Customer",
            Email = "customer@example.com",
            NormalizedEmail = "CUSTOMER@EXAMPLE.COM",
            Role = UserRoles.Customer,
            IsActive = true
        };
        user.PasswordHash = passwordHasher.HashPassword(user, "a-long-test-password");
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetByNormalizedEmailAsync("CUSTOMER@EXAMPLE.COM", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var tokens = new Mock<IJwtTokenService>();
        tokens.Setup(tokenService => tokenService.CreateToken(user))
            .Returns(new IssuedJwtToken("valid-token", DateTime.UtcNow.AddMinutes(15)));
        var service = new AuthService(repository.Object, passwordHasher, tokens.Object);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = "CUSTOMER@example.com",
            Password = "a-long-test-password"
        });

        Assert.True(result.Succeeded);
        Assert.Equal("valid-token", result.Value!.AccessToken);
        tokens.Verify(tokenService => tokenService.CreateToken(user), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_RejectsWrongPassword()
    {
        var passwordHasher = new PasswordHasher<User>();
        var user = new User { UserId = 5, IsActive = true };
        user.PasswordHash = passwordHasher.HashPassword(user, "correct-password");
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var tokens = new Mock<IJwtTokenService>();
        var service = new AuthService(repository.Object, passwordHasher, tokens.Object);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = "customer@example.com",
            Password = "incorrect-password"
        });

        Assert.Equal(AuthError.Unauthorized, result.Error);
        tokens.Verify(tokenService => tokenService.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_RejectsInactiveUser()
    {
        var passwordHasher = new PasswordHasher<User>();
        var user = new User { UserId = 5, IsActive = false };
        user.PasswordHash = passwordHasher.HashPassword(user, "correct-password");
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var tokens = new Mock<IJwtTokenService>();
        var service = new AuthService(repository.Object, passwordHasher, tokens.Object);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = "customer@example.com",
            Password = "correct-password"
        });

        Assert.Equal(AuthError.Unauthorized, result.Error);
        tokens.Verify(tokenService => tokenService.CreateToken(It.IsAny<User>()), Times.Never);
    }
}
