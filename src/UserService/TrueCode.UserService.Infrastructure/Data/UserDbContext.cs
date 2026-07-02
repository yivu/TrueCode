using Microsoft.EntityFrameworkCore;
using TrueCode.UserService.Domain.Entities;

namespace TrueCode.UserService.Infrastructure.Data;

public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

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
    }
}
