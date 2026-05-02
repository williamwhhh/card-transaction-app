namespace CardApi.Application.Contracts;

public sealed record AvailableBalanceResponse(
    Guid CardId,
    decimal AvailableBalance,
    string CurrencyCode,
    decimal ExchangeRateUsed,
    string SourceCurrencyCode);
