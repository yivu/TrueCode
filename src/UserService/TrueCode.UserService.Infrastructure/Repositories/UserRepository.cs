using Microsoft.EntityFrameworkCore;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Interfaces;
using TrueCode.UserService.Infrastructure.Data;

namespace TrueCode.UserService.Infrastructure.Repositories;

internal sealed class UserRepository(UserDbContext db) : IUserRepository
{
    public Task<User?> FindByNameAsync(string name, CancellationToken ct = default)
        => db.Users.FirstOrDefaultAsync(u => u.Name == name, ct);

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
        => db.Users.AnyAsync(u => u.Name == name, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }
}
