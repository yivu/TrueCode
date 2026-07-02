using FluentAssertions;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using TrueCode.Shared.Settings;
using TrueCode.UserService.Infrastructure.Services;

namespace TrueCode.UserService.Tests;

[TestFixture]
public class JwtTokenServiceTests
{
    private JwtTokenService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var settings = new JwtSettings
        {
            Secret = "super-secret-key-that-is-long-enough-for-hmac",
            Issuer = "TrueCode",
            Audience = "TrueCode",
            ExpirationMinutes = 60
        };
        _service = new JwtTokenService(Options.Create(settings));
    }

    [Test]
    public void GenerateToken_ReturnsNonEmptyString()
    {
        var token = _service.GenerateToken(1, "alice");

        token.Should().NotBeNullOrWhiteSpace();
    }

    [Test]
    public void GenerateToken_ReturnsDifferentTokensForDifferentUsers()
    {
        var token1 = _service.GenerateToken(1, "alice");
        var token2 = _service.GenerateToken(2, "bob");

        token1.Should().NotBe(token2);
    }

    [Test]
    public void GenerateToken_ReturnsDifferentTokensOnSubsequentCallsForSameUser()
    {
        var token1 = _service.GenerateToken(1, "alice");
        var token2 = _service.GenerateToken(1, "alice");

        // Jti claim is a new Guid each call, so tokens differ
        token1.Should().NotBe(token2);
    }

    [Test]
    public void IsRevoked_ReturnsFalseForFreshToken()
    {
        var token = _service.GenerateToken(1, "alice");

        _service.IsRevoked(token).Should().BeFalse();
    }

    [Test]
    public void RevokeToken_CausesIsRevokedToReturnTrue()
    {
        var token = _service.GenerateToken(1, "alice");

        _service.RevokeToken(token);

        _service.IsRevoked(token).Should().BeTrue();
    }

    [Test]
    public void RevokeToken_DoesNotAffectOtherTokens()
    {
        var token1 = _service.GenerateToken(1, "alice");
        var token2 = _service.GenerateToken(2, "bob");

        _service.RevokeToken(token1);

        _service.IsRevoked(token2).Should().BeFalse();
    }

    [Test]
    public void RevokeToken_CalledTwiceWithSameToken_DoesNotThrow()
    {
        var token = _service.GenerateToken(1, "alice");

        var act = () =>
        {
            _service.RevokeToken(token);
            _service.RevokeToken(token);
        };

        act.Should().NotThrow();
    }

    [Test]
    public void IsRevoked_ReturnsFalseForUnknownToken()
    {
        _service.IsRevoked("unknown.token.value").Should().BeFalse();
    }
}
