using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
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
        _service = new JwtTokenService(Options.Create(settings), new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));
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
    public async Task IsRevoked_ReturnsFalseForFreshToken()
    {
        var token = _service.GenerateToken(1, "alice");

        (await _service.IsRevokedAsync(token)).Should().BeFalse();
    }

    [Test]
    public async Task RevokeToken_CausesIsRevokedToReturnTrue()
    {
        var token = _service.GenerateToken(1, "alice");

        await _service.RevokeTokenAsync(token);

        (await _service.IsRevokedAsync(token)).Should().BeTrue();
    }

    [Test]
    public async Task RevokeToken_DoesNotAffectOtherTokens()
    {
        var token1 = _service.GenerateToken(1, "alice");
        var token2 = _service.GenerateToken(2, "bob");

        await _service.RevokeTokenAsync(token1);

        (await _service.IsRevokedAsync(token2)).Should().BeFalse();
    }

    [Test]
    public async Task RevokeToken_CalledTwiceWithSameToken_DoesNotThrow()
    {
        var token = _service.GenerateToken(1, "alice");

        var act = async () =>
        {
            await _service.RevokeTokenAsync(token);
            await _service.RevokeTokenAsync(token);
        };

        await act.Should().NotThrowAsync();
    }

    [Test]
    public async Task IsRevoked_ReturnsFalseForUnknownToken()
    {
        (await _service.IsRevokedAsync("unknown.token.value")).Should().BeFalse();
    }
}
