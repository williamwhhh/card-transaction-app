using CardApi.Application.Abstractions;
using CardApi.Infrastructure.Persistence;
using CardApi.Tests.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CardApi.Tests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private SqliteConnection _connection = null!;

    public Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        return _connection.OpenAsync();
    }

    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<ITreasuryExchangeRateProvider>();

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            services.AddSingleton<ITreasuryExchangeRateProvider>(_ =>
                new FakeTreasuryExchangeRateProvider(
                [
                    new("EUR", new DateOnly(2025, 3, 31), 0.92m),
                    new("JPY", new DateOnly(2025, 3, 31), 149.50m),
                    new("AUD", new DateOnly(2025, 3, 31), 1.58m)
                ]));
        });
    }
}
