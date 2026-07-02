using Moq;
using NUnit.Framework;
using TrueCode.UserService.Application.Commands;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Tests;

[TestFixture]
public class LogoutCommandHandlerTests
{
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly LogoutCommandHandler _handler;

    public LogoutCommandHandlerTests()
    {
        _handler = new LogoutCommandHandler(_jwt.Object);
    }

    [Test]
    public async Task WhenLogout_ThenTokenIsRevoked()
    {
        _jwt.Setup(j => j.RevokeTokenAsync("my-token", default)).Returns(Task.CompletedTask);

        await _handler.Handle(new LogoutCommand("my-token"), default);

        _jwt.Verify(j => j.RevokeTokenAsync("my-token", default), Times.Once);
    }
}
