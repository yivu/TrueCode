using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrueCode.Shared.Settings;
using TrueCode.UserService.Domain.Interfaces;
using TrueCode.UserService.Infrastructure.Data;
using TrueCode.UserService.Infrastructure.Repositories;
using TrueCode.UserService.Infrastructure.Services;

namespace TrueCode.UserService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<UserDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.Configure<BcryptSettings>(configuration.GetSection("BcryptSettings"));

        services.AddStackExchangeRedisCache(opts =>
            opts.Configuration = configuration.GetConnectionString("Redis"));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<JwtTokenService>();
        services.AddSingleton<IJwtTokenService>(sp => sp.GetRequiredService<JwtTokenService>());

        return services;
    }
}
