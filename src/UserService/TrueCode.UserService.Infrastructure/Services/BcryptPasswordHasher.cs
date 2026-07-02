using Microsoft.Extensions.Options;
using TrueCode.Shared.Settings;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Infrastructure.Services;

internal sealed class BcryptPasswordHasher : IPasswordHasher
{
    private readonly int _workFactor;

    public BcryptPasswordHasher(IOptions<BcryptSettings> options)
    {
        _workFactor = options.Value.WorkFactor;
    }

    public string Hash(string password)
    {
        var salt = BCrypt.Net.BCrypt.GenerateSalt(_workFactor);
        return BCrypt.Net.BCrypt.HashPassword(password, salt);
    }

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
