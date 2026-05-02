using CardApi.Domain.Entities;

namespace CardApi.Application.Repositories;

public interface ICardRepository
{
    Task AddAsync(Card card, CancellationToken cancellationToken);

    Task<Card?> GetByIdAsync(Guid cardId, CancellationToken cancellationToken);

    Task<Card?> GetByIdWithTransactionsAsync(Guid cardId, CancellationToken cancellationToken);
}
