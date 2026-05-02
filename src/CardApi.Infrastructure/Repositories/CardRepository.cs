using CardApi.Application.Repositories;
using CardApi.Domain.Entities;
using CardApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardApi.Infrastructure.Repositories;

public sealed class CardRepository(AppDbContext dbContext) : ICardRepository
{
    public async Task AddAsync(Card card, CancellationToken cancellationToken)
    {
        await dbContext.Cards.AddAsync(card, cancellationToken);
    }

    public Task<Card?> GetByIdAsync(Guid cardId, CancellationToken cancellationToken)
    {
        return dbContext.Cards.SingleOrDefaultAsync(card => card.Id == cardId, cancellationToken);
    }

    public Task<Card?> GetByIdWithTransactionsAsync(Guid cardId, CancellationToken cancellationToken)
    {
        return dbContext.Cards
            .Include(card => card.Transactions)
            .SingleOrDefaultAsync(card => card.Id == cardId, cancellationToken);
    }
}
