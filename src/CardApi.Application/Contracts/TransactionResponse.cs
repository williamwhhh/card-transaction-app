namespace CardApi.Application.Contracts;

public sealed record TransactionResponse(
    Guid Id,
    string Description,
    DateOnly TransactionDate,
    decimal OriginalAmount,
    string OriginalCurrencyCode,
    decimal ExchangeRateUsed,
    decimal ConvertedAmount,
    string TargetCurrencyCode);
