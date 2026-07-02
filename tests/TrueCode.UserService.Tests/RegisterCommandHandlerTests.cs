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
public class RegisterCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        _handler = new RegisterCommandHandler(_userRepo.Object, _hasher.Object, _jwt.Object);
    }

    [Test]
    public async Task WhenUserDoesNotExist_ThenRegistersAndReturnsToken()
    {
        _userRepo.Setup(r => r.ExistsByNameAsync("alice", default)).ReturnsAsync(false);
        _hasher.Setup(h => h.Hash("pass")).Returns("hashed");
        _jwt.Setup(j => j.GenerateToken(It.IsAny<int>(), "alice")).Returns("jwt-token");

        var result = await _handler.Handle(new RegisterCommand("alice", "pass"), default);

        result.Should().BeEquivalentTo(new AuthResponse("jwt-token"));
        _userRepo.Verify(r => r.AddAsync(It.Is<User>(u => u.Name == "alice" && u.Password == "hashed"), default), Times.Once);
    }

    [Test]
    public void WhenUserAlreadyExists_ThenThrowsUserAlreadyExistsException()
    {
        _userRepo.Setup(r => r.ExistsByNameAsync("alice", default)).ReturnsAsync(true);

        Assert.ThrowsAsync<UserAlreadyExistsException>(
            () => _handler.Handle(new RegisterCommand("alice", "pass"), default));
    }
}
