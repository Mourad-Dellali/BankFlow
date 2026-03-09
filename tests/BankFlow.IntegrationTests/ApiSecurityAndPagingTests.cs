using System.Net;
using System.Net.Http.Json;
using BankFlow.Application.Contracts.Audit;
using BankFlow.Domain.Entities;
using BankFlow.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace BankFlow.IntegrationTests;

public sealed class ApiSecurityAndPagingTests : IClassFixture<ApiTestWebApplicationFactory>
{
    private readonly ApiTestWebApplicationFactory _factory;

    public ApiSecurityAndPagingTests(ApiTestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AccountsGetById_WithoutToken_Returns401Unauthorized()
    {
        await _factory.ResetDatabaseAsync();
        using var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/v1/accounts/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuditLogs_WithTellerToken_Returns403Forbidden()
    {
        await _factory.ResetDatabaseAsync();
        using var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Teller");
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, "teller");

        var response = await client.GetAsync("/api/v1/audit-logs");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AuditLogs_Paging_ReturnsDeterministicPages()
    {
        await _factory.ResetDatabaseAsync();
        using var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Manager");
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, "manager");

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<BankFlowDbContext>();

            dbContext.AuditLogs.RemoveRange(dbContext.AuditLogs);
            dbContext.AuditLogs.AddRange(
                new AuditLog
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Action = "A1",
                    Method = "POST",
                    Path = "/a1",
                    Username = "manager",
                    StatusCode = 200,
                    CreatedUtc = new DateTime(2026, 3, 9, 10, 0, 0, DateTimeKind.Utc)
                },
                new AuditLog
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    Action = "A2",
                    Method = "POST",
                    Path = "/a2",
                    Username = "manager",
                    StatusCode = 200,
                    CreatedUtc = new DateTime(2026, 3, 9, 10, 1, 0, DateTimeKind.Utc)
                },
                new AuditLog
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                    Action = "A3",
                    Method = "POST",
                    Path = "/a3",
                    Username = "manager",
                    StatusCode = 200,
                    CreatedUtc = new DateTime(2026, 3, 9, 10, 2, 0, DateTimeKind.Utc)
                });

            await dbContext.SaveChangesAsync();
        }

        var page1Response = await client.GetAsync("/api/v1/audit-logs?page=1&pageSize=2");
        var page2Response = await client.GetAsync("/api/v1/audit-logs?page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, page1Response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page2Response.StatusCode);

        var page1 = await page1Response.Content.ReadFromJsonAsync<List<AuditLogResponse>>();
        var page2 = await page2Response.Content.ReadFromJsonAsync<List<AuditLogResponse>>();

        Assert.NotNull(page1);
        Assert.NotNull(page2);

        Assert.Equal(2, page1.Count);
        Assert.Single(page2);

        Assert.Equal("A3", page1[0].Action);
        Assert.Equal("A2", page1[1].Action);
        Assert.Equal("A1", page2[0].Action);
    }
}
