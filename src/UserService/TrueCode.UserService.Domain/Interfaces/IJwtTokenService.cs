namespace TrueCode.UserService.Domain.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(int userId, string userName);
    void RevokeToken(string token);
}
