using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TrueCode.Shared.Settings;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Infrastructure.Services;

public sealed class JwtTokenService(IOptions<JwtSettings> options, IDistributedCache cache) : IJwtTokenService
{
    private readonly JwtSettings _settings = options.Value;
    private static readonly JwtSecurityTokenHandler TokenHandler = new();

    public string GenerateToken(int userId, string userName)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, userName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),
            signingCredentials: creds);

        return TokenHandler.WriteToken(token);
    }

    public async Task RevokeTokenAsync(string rawToken, CancellationToken cancellationToken = default)
    {
        if (!TokenHandler.CanReadToken(rawToken))
            return;

        var jwt = TokenHandler.ReadJwtToken(rawToken);
        var jti = jwt.Id;
        var expiry = jwt.ValidTo;

        if (string.IsNullOrEmpty(jti))
            return;

        var ttl = expiry - DateTime.UtcNow;
        if (ttl <= TimeSpan.Zero)
            return;

        await cache.SetStringAsync(
            BlacklistKey(jti),
            "1",
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
            cancellationToken);
    }

    public async Task<bool> IsRevokedAsync(string rawToken, CancellationToken cancellationToken = default)
    {
        if (!TokenHandler.CanReadToken(rawToken))
            return false;

        string jti;
        try
        {
            jti = TokenHandler.ReadJwtToken(rawToken).Id;
        }
        catch (Exception)
        {
            return false;
        }

        if (string.IsNullOrEmpty(jti))
            return false;

        return await cache.GetStringAsync(BlacklistKey(jti), cancellationToken) is not null;
    }

    private static string BlacklistKey(string jti) => $"token_blacklist:{jti}";
}
