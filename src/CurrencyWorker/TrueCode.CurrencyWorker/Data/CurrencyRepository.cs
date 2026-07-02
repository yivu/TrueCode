using Microsoft.EntityFrameworkCore;
using TrueCode.Shared.Entities;

namespace TrueCode.CurrencyWorker.Data;

internal sealed class CurrencyRepository(CurrencyDbContext db)
{
    /// <summary>Inserts or updates each currency by name.</summary>
    public async Task UpsertAsync(IEnumerable<Currency> currencies, CancellationToken ct)
    {
        foreach (var incoming in currencies)
        {
            var existing = await db.Currencies.FirstOrDefaultAsync(c => c.Name == incoming.Name, ct);
            if (existing is null)
                db.Currencies.Add(incoming);
            else
                existing.Rate = incoming.Rate;
        }

        await db.SaveChangesAsync(ct);
    }
}
