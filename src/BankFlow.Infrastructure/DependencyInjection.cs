using BankFlow.Application.Abstractions;
using BankFlow.Domain.Entities;
using BankFlow.Domain.Enums;
using BankFlow.Infrastructure.Caching;
using BankFlow.Infrastructure.Persistence;
using BankFlow.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"];
        services.AddDbContext<BankFlowDbContext>(options =>
        {
            if (string.Equals(provider, "InMemory", StringComparison.OrdinalIgnoreCase))
            {
                options.UseInMemoryDatabase("BankFlowDev");
                return;
            }

            options.UseNpgsql(configuration.GetConnectionString("BankFlowDb"));
        });

        services.AddScoped<IBankFlowDbContext>(provider => provider.GetRequiredService<BankFlowDbContext>());
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration["Redis:Configuration"];
            options.InstanceName = configuration["Redis:InstanceName"];
        });
        services.AddScoped<IResponseCacheService, ResponseCacheService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BankFlowDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        if (!await dbContext.Users.AnyAsync())
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
            var seedUsers = new[]
            {
                new User { Username = "manager", Role = UserRole.Manager },
                new User { Username = "teller", Role = UserRole.Teller },
                new User { Username = "auditor", Role = UserRole.Auditor }
            };

            foreach (var user in seedUsers)
            {
                user.PasswordHash = hasher.HashPassword(user, "P@ssword123!");
            }

            dbContext.Users.AddRange(seedUsers);
            await dbContext.SaveChangesAsync();
        }
    }
}
