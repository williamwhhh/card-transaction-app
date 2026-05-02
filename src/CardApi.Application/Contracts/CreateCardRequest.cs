using System.ComponentModel.DataAnnotations;

namespace CardApi.Application.Contracts;

public sealed class CreateCardRequest
{
    private const double MinAmount = 0.01;
    private const double MaxAmount = 999_999_999_999.99;

    [Required]
    [Range(MinAmount, MaxAmount, ErrorMessage = "Credit limit must be between 0.01 and 999,999,999,999.99")]    
    public decimal CreditLimit { get; init; }

    public string CurrencyCode { get; init; } = "USD";
}
