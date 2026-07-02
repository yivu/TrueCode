using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrueCode.FinanceService.Domain.Interfaces;
using TrueCode.FinanceService.Infrastructure.Data;
using TrueCode.FinanceService.Infrastructure.Repositories;

namespace TrueCode.FinanceService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FinanceDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddStackExchangeRedisCache(opts =>
            opts.Configuration = configuration.GetConnectionString("Redis"));

        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IUserFavoriteRepository, UserFavoriteRepository>();

        return services;
    }
}
