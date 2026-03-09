using BankFlow.Infrastructure;
using BankFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BankFlow.IntegrationTests;

public sealed class ApiTestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            var testSettings = new Dictionary<string, string?>
            {
                ["Database:Provider"] = "InMemory",
                ["Jwt:Issuer"] = "BankFlow.Test",
                ["Jwt:Audience"] = "BankFlow.Test.Clients",
                ["Jwt:SecretKey"] = "A_SUPER_LONG_TEST_SECRET_KEY_FOR_JWT_123456789",
                ["Jwt:ExpiryMinutes"] = "60",
                ["Observability:Otlp:Endpoint"] = string.Empty,
                ["Redis:Configuration"] = "localhost:6379",
                ["Redis:InstanceName"] = "BankFlowTest"
            };

            configBuilder.AddInMemoryCollection(testSettings);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
            services.AddDistributedMemoryCache();

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName,
                    _ => { });
        });
    }

    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BankFlowDbContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await Services.InitializeDatabaseAsync();
    }
}
