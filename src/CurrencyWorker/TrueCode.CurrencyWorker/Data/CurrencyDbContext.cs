using Microsoft.EntityFrameworkCore;
using TrueCode.Shared.Entities;

namespace TrueCode.CurrencyWorker.Data;

public class CurrencyDbContext(DbContextOptions<CurrencyDbContext> options) : DbContext(options)
{
    public DbSet<Currency> Currencies => Set<Currency>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(e =>
        {
            e.ToTable("currency");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.Name).HasColumnName("name").IsRequired();
            e.Property(x => x.Rate).HasColumnName("rate").HasColumnType("numeric(18,6)");
        });
    }
}
