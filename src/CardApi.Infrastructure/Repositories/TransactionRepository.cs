using CardApi.Application.Repositories;
using CardApi.Domain.Entities;
using CardApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardApi.Infrastructure.Repositories;

public sealed class TransactionRepository(AppDbContext dbContext) : ITransactionRepository
{
    public async Task AddAsync(PurchaseTransaction transaction, CancellationToken cancellationToken)
    {
        await dbContext.PurchaseTransactions.AddAsync(transaction, cancellationToken);
    }

    public Task<PurchaseTransaction?> GetByIdWithCardAsync(Guid transactionId, CancellationToken cancellationToken)
    {
        return dbContext.PurchaseTransactions
            .Include(transaction => transaction.Card)
            .SingleOrDefaultAsync(transaction => transaction.Id == transactionId, cancellationToken);
    }
}
