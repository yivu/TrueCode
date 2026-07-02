using TrueCode.UserService.Domain.Entities;

namespace TrueCode.UserService.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByNameAsync(string name, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
}
