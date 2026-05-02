using CardApi.Application.Abstractions;
using CardApi.Application.Repositories;
using CardApi.Application.Services;
using CardApi.Application.Services.Interfaces;
using CardApi.Infrastructure.Persistence;
using CardApi.Infrastructure.Repositories;
using CardApi.Infrastructure.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TreasuryApiOptions>(
            configuration.GetSection(TreasuryApiOptions.SectionName));

        var connectionString = configuration.GetConnectionString("CardApi")
            ?? "Data Source=cardapi.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));
        services.AddMemoryCache();

        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());

        services.AddHttpClient<ITreasuryExchangeRateProvider, TreasuryExchangeRateProvider>((provider, client) =>
        {
            var treasuryOptions = provider
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<TreasuryApiOptions>>()
                .Value;

            client.BaseAddress = new Uri(treasuryOptions.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(15);
        });

        services.AddScoped<ICurrencyConversionService, CurrencyConversionService>();
        services.AddScoped<ICardService, CardService>();
        services.AddScoped<ITransactionService, TransactionService>();

        return services;
    }
}
