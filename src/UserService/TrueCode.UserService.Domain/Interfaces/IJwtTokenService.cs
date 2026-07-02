namespace TrueCode.UserService.Domain.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(int userId, string userName);
    Task RevokeTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<bool> IsRevokedAsync(string token, CancellationToken cancellationToken = default);
}
