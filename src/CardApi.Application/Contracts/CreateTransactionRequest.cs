using System.ComponentModel.DataAnnotations;

namespace CardApi.Application.Contracts;

public sealed class CreateTransactionRequest
{
    [Required]
    [MaxLength(200)]
    public string Description { get; init; } = string.Empty;

    public DateOnly TransactionDate { get; init; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Amount { get; init; }
}
