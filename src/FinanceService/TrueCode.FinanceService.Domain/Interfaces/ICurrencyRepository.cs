using TrueCode.FinanceService.Domain.Entities;

namespace TrueCode.FinanceService.Domain.Interfaces;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAllAsync(CancellationToken ct = default);
    Task<Currency?> FindByIdAsync(int id, CancellationToken ct = default);
    Task<List<Currency>> FindByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
}
