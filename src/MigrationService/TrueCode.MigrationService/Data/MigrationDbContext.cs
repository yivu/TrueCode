using Microsoft.EntityFrameworkCore;
using TrueCode.Shared.Entities;

namespace TrueCode.MigrationService.Data;

public class MigrationDbContext(DbContextOptions<MigrationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("user");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.Name).HasColumnName("name").IsRequired();
            e.Property(x => x.Password).HasColumnName("password").IsRequired();
        });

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
            e.HasIndex(x => new { x.UserId, x.CurrencyId }).IsUnique();
        });
    }
}
