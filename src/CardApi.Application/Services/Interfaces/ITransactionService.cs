using CardApi.Application.Contracts;

namespace CardApi.Application.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionCreatedResponse> CreateAsync(
        Guid cardId,
        CreateTransactionRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResponse> GetConvertedAsync(
        Guid transactionId,
        string targetCurrencyCode,
        CancellationToken cancellationToken);
}
