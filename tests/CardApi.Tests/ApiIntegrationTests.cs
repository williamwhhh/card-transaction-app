using System.Net;
using System.Net.Http.Json;
using CardApi.Application.Contracts;

namespace CardApi.Tests;

public sealed class ApiIntegrationTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateCard_StoreTransaction_AndRetrieveConvertedTransaction()
    {
        var createCardResponse = await _client.PostAsJsonAsync("/api/cards", new CreateCardRequest
        {
            CreditLimit = 1000m,
            CurrencyCode = "USD"
        });

        createCardResponse.EnsureSuccessStatusCode();
        var card = await createCardResponse.Content.ReadFromJsonAsync<CardResponse>();
        Assert.NotNull(card);

        var createTransactionResponse = await _client.PostAsJsonAsync(
            $"/api/cards/{card!.Id}/transactions",
            new CreateTransactionRequest
            {
                Description = "Flight",
                TransactionDate = new DateOnly(2025, 4, 1),
                Amount = 120m
            });

        createTransactionResponse.EnsureSuccessStatusCode();
        var transaction = await createTransactionResponse.Content.ReadFromJsonAsync<TransactionCreatedResponse>();
        Assert.NotNull(transaction);

        var converted = await _client.GetFromJsonAsync<TransactionResponse>(
            $"/api/transactions/{transaction!.Id}?currency=JPY");

        Assert.NotNull(converted);
        Assert.Equal(17940.00m, converted!.ConvertedAmount);
        Assert.Equal(149.50m, converted.ExchangeRateUsed);
    }

    [Fact]
    public async Task GetAvailableBalance_ReturnsLatestConvertedBalance()
    {
        var createCardResponse = await _client.PostAsJsonAsync("/api/cards", new CreateCardRequest
        {
            CreditLimit = 500m,
            CurrencyCode = "USD"
        });

        var card = await createCardResponse.Content.ReadFromJsonAsync<CardResponse>();
        Assert.NotNull(card);

        await _client.PostAsJsonAsync(
            $"/api/cards/{card!.Id}/transactions",
            new CreateTransactionRequest
            {
                Description = "Dinner",
                TransactionDate = new DateOnly(2025, 4, 2),
                Amount = 40m
            });

        var balance = await _client.GetFromJsonAsync<AvailableBalanceResponse>(
            $"/api/cards/{card.Id}/available-balance?currency=AUD");

        Assert.NotNull(balance);
        Assert.Equal(726.80m, balance!.AvailableBalance);
        Assert.Equal(1.58m, balance.ExchangeRateUsed);
    }

    [Fact]
    public async Task GetTransaction_ReturnsUnprocessableEntityWhenConversionRateMissing()
    {
        var createCardResponse = await _client.PostAsJsonAsync("/api/cards", new CreateCardRequest
        {
            CreditLimit = 500m,
            CurrencyCode = "USD"
        });

        var card = await createCardResponse.Content.ReadFromJsonAsync<CardResponse>();
        Assert.NotNull(card);

        var createTransactionResponse = await _client.PostAsJsonAsync(
            $"/api/cards/{card!.Id}/transactions",
            new CreateTransactionRequest
            {
                Description = "Books",
                TransactionDate = new DateOnly(2025, 4, 3),
                Amount = 20m
            });

        var transaction = await createTransactionResponse.Content.ReadFromJsonAsync<TransactionCreatedResponse>();
        Assert.NotNull(transaction);

        var response = await _client.GetAsync($"/api/transactions/{transaction!.Id}?currency=CHF");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }
}
