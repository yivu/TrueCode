using Microsoft.EntityFrameworkCore;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;
using TrueCode.FinanceService.Infrastructure.Data;

namespace TrueCode.FinanceService.Infrastructure.Repositories;

internal sealed class CurrencyRepository(FinanceDbContext db) : ICurrencyRepository
{
    public Task<List<Currency>> GetAllAsync(CancellationToken ct = default)
        => db.Currencies.ToListAsync(ct);

    public Task<Currency?> FindByIdAsync(int id, CancellationToken ct = default)
        => db.Currencies.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<List<Currency>> FindByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
        => db.Currencies.Where(c => ids.Contains(c.Id)).ToListAsync(ct);
}
