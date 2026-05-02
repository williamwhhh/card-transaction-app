namespace CardApi.Application.Contracts;

public sealed record CardResponse(
    Guid Id,
    decimal CreditLimit,
    string CurrencyCode);
