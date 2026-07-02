using Microsoft.EntityFrameworkCore;
using TrueCode.FinanceService.Domain.Entities;

namespace TrueCode.FinanceService.Infrastructure.Data;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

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

        modelBuilder.Entity<UserFavorite>(e =>
        {
            e.ToTable("user_favorite");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.CurrencyId).HasColumnName("currency_id");
            e.HasOne(x => x.Currency).WithMany().HasForeignKey(x => x.CurrencyId);
            e.HasIndex(x => new { x.UserId, x.CurrencyId }).IsUnique();
        });
    }
}
