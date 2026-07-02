using Microsoft.EntityFrameworkCore;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;
using TrueCode.FinanceService.Infrastructure.Data;

namespace TrueCode.FinanceService.Infrastructure.Repositories;

internal sealed class UserFavoriteRepository(FinanceDbContext db) : IUserFavoriteRepository
{
    public Task<List<UserFavorite>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => db.UserFavorites.Include(f => f.Currency).Where(f => f.UserId == userId).ToListAsync(ct);

    public async Task<HashSet<int>> GetFavoriteCurrencyIdsAsync(int userId, CancellationToken ct = default)
    {
        var ids = await db.UserFavorites
            .Where(f => f.UserId == userId)
            .Select(f => f.CurrencyId)
            .ToListAsync(ct);
        return [..ids];
    }

    public async Task AddAsync(UserFavorite favorite, CancellationToken ct = default)
    {
        db.UserFavorites.Add(favorite);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddRangeAsync(IEnumerable<UserFavorite> favorites, CancellationToken ct = default)
    {
        db.UserFavorites.AddRange(favorites);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveAsync(int userId, int currencyId, CancellationToken ct = default)
    {
        var existing = await db.UserFavorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.CurrencyId == currencyId, ct);

        if (existing is null) return false;

        db.UserFavorites.Remove(existing);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<int> RemoveRangeAsync(int userId, IEnumerable<int> currencyIds, CancellationToken ct = default)
    {
        var ids = currencyIds as ICollection<int> ?? currencyIds.ToList();
        var toRemove = await db.UserFavorites
            .Where(f => f.UserId == userId && ids.Contains(f.CurrencyId))
            .ToListAsync(ct);

        if (toRemove.Count == 0) return 0;

        db.UserFavorites.RemoveRange(toRemove);
        await db.SaveChangesAsync(ct);
        return toRemove.Count;
    }

    public Task<bool> ExistsAsync(int userId, int currencyId, CancellationToken ct = default)
        => db.UserFavorites.AnyAsync(f => f.UserId == userId && f.CurrencyId == currencyId, ct);
}
