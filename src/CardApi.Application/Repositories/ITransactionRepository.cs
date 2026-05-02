using CardApi.Domain.Entities;

namespace CardApi.Application.Repositories;

public interface ITransactionRepository
{
    Task AddAsync(PurchaseTransaction transaction, CancellationToken cancellationToken);

    Task<PurchaseTransaction?> GetByIdWithCardAsync(Guid transactionId, CancellationToken cancellationToken);
}
