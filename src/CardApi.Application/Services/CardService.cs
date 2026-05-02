using CardApi.Application.Common;
using CardApi.Application.Contracts;
using CardApi.Application.Abstractions;
using CardApi.Application.Repositories;
using CardApi.Application.Services.Interfaces;
using CardApi.Domain.Entities;
using CardApi.Domain.ValueObjects;

namespace CardApi.Application.Services;

public sealed class CardService(
    ICardRepository cardRepository,
    IUnitOfWork unitOfWork,
    ICurrencyConversionService currencyConversionService) : ICardService
{
    public async Task<CardResponse> CreateAsync(CreateCardRequest request, CancellationToken cancellationToken)
    {
        if (request.CreditLimit <= 0)
        {
            throw new ValidationException("Credit limit must be greater than zero.");
        }

        var card = new Card
        {
            Id = Guid.NewGuid(),
            CreditLimit = new Money(request.CreditLimit, CurrencyCode.Normalize(request.CurrencyCode))
        };

        await cardRepository.AddAsync(card, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CardResponse(card.Id, card.CreditLimit.Amount, card.CreditLimit.CurrencyCode);
    }

    public async Task<AvailableBalanceResponse> GetAvailableBalanceAsync(
        Guid cardId,
        string targetCurrencyCode,
        CancellationToken cancellationToken)
    {
        var card = await cardRepository.GetByIdWithTransactionsAsync(cardId, cancellationToken);

        if (card is null)
        {
            throw new NotFoundException($"Card '{cardId}' was not found.");
        }

        var totalSpent = card.Transactions
            .Select(transaction => transaction.Amount)
            .Aggregate(Money.Zero(card.CreditLimit.CurrencyCode), static (current, next) => current.Add(next));
        var availableBalance = card.CreditLimit.Subtract(totalSpent);

        var conversion = await currencyConversionService.ConvertUsingLatestRateAsync(
            availableBalance,
            targetCurrencyCode,
            cancellationToken);

        return new AvailableBalanceResponse(
            card.Id,
            conversion.ConvertedAmount.Amount,
            conversion.ConvertedAmount.CurrencyCode,
            conversion.ExchangeRateUsed,
            conversion.OriginalAmount.CurrencyCode);
    }
}
