namespace TrueCode.Shared.Interfaces;

/// <summary>Stores revoked JWT tokens until they expire.</summary>
public interface ITokenBlacklist
{
    void Revoke(string token);
    bool IsRevoked(string token);
}
