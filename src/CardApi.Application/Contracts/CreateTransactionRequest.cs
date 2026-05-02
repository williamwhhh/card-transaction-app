using System.ComponentModel.DataAnnotations;

namespace CardApi.Application.Contracts;

public sealed class CreateTransactionRequest
{
    private const double MinAmount = 0.01;
    private const double MaxAmount = 999_999_999_999.99;

    [Required]
    [MaxLength(200)]
    public string Description { get; init; } = string.Empty;

    public DateOnly TransactionDate { get; init; }

    [Range(MinAmount, MaxAmount, ErrorMessage = "Amount must be between 0.01 and 999,999,999,999.99")]
    public decimal Amount { get; init; }
}
