using TrueCode.FinanceService.Domain.Entities;

namespace TrueCode.FinanceService.Domain.Interfaces;

public interface IUserFavoriteRepository
{
    Task<List<UserFavorite>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<HashSet<int>> GetFavoriteCurrencyIdsAsync(int userId, CancellationToken ct = default);
    Task AddAsync(UserFavorite favorite, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<UserFavorite> favorites, CancellationToken ct = default);
    Task<bool> RemoveAsync(int userId, int currencyId, CancellationToken ct = default);
    Task<int> RemoveRangeAsync(int userId, IEnumerable<int> currencyIds, CancellationToken ct = default);
    Task<bool> ExistsAsync(int userId, int currencyId, CancellationToken ct = default);
}
