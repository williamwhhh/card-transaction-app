using System.ComponentModel.DataAnnotations;

namespace CardApi.Application.Contracts;

public sealed class CreateCardRequest
{
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal CreditLimit { get; init; }

    public string CurrencyCode { get; init; } = "USD";
}
