namespace CardApi.Application.Contracts;

public sealed record TransactionCreatedResponse(
    Guid Id,
    Guid CardId,
    string Description,
    DateOnly TransactionDate,
    decimal Amount,
    string CurrencyCode);
