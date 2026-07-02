using FluentAssertions;
using Moq;
using NUnit.Framework;
using TrueCode.UserService.Application.Commands;
using TrueCode.UserService.Application.DTOs;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Exceptions;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Tests;

[TestFixture]
public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _handler = new LoginCommandHandler(_userRepo.Object, _hasher.Object, _jwt.Object);
    }

    [Test]
    public async Task WhenCredentialsAreValid_ThenReturnsToken()
    {
        var user = new User { Id = 1, Name = "alice", Password = "hashed" };
        _userRepo.Setup(r => r.FindByNameAsync("alice", default)).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pass", "hashed")).Returns(true);
        _jwt.Setup(j => j.GenerateToken(1, "alice")).Returns("jwt-token");

        var result = await _handler.Handle(new LoginCommand("alice", "pass"), default);

        result.Should().BeEquivalentTo(new AuthResponse("jwt-token"));
    }

    [Test]
    public void WhenUserNotFound_ThenThrowsUserNotFoundException()
    {
        _userRepo.Setup(r => r.FindByNameAsync("alice", default)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(
            () => _handler.Handle(new LoginCommand("alice", "pass"), default));
    }

    [Test]
    public void WhenPasswordIsWrong_ThenThrowsInvalidCredentialsException()
    {
        var user = new User { Id = 1, Name = "alice", Password = "hashed" };
        _userRepo.Setup(r => r.FindByNameAsync("alice", default)).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("wrong", "hashed")).Returns(false);

        Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _handler.Handle(new LoginCommand("alice", "wrong"), default));
    }
}
