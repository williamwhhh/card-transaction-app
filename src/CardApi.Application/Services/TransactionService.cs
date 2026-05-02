using CardApi.Application.Common;
using CardApi.Application.Contracts;
using CardApi.Application.Abstractions;
using CardApi.Application.Repositories;
using CardApi.Application.Services.Interfaces;
using CardApi.Domain.Entities;
using CardApi.Domain.ValueObjects;

namespace CardApi.Application.Services;

public sealed class TransactionService(
    ICardRepository cardRepository,
    ITransactionRepository transactionRepository,
    IUnitOfWork unitOfWork,
    ICurrencyConversionService currencyConversionService) : ITransactionService
{
    public async Task<TransactionCreatedResponse> CreateAsync(
        Guid cardId,
        CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ValidationException("Transaction description is required.");
        }

        if (request.Amount <= 0)
        {
            throw new ValidationException("Transaction amount must be greater than zero.");
        }

        if (request.TransactionDate == default)
        {
            throw new ValidationException("Transaction date is required.");
        }

        var card = await cardRepository.GetByIdAsync(cardId, cancellationToken);

        if (card is null)
        {
            throw new NotFoundException($"Card '{cardId}' was not found.");
        }

        var transaction = new PurchaseTransaction
        {
            Id = Guid.NewGuid(),
            CardId = card.Id,
            Description = request.Description.Trim(),
            TransactionDate = request.TransactionDate,
            Amount = new Money(request.Amount, card.CreditLimit.CurrencyCode)
        };

        await transactionRepository.AddAsync(transaction, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionCreatedResponse(
            transaction.Id,
            transaction.CardId,
            transaction.Description,
            transaction.TransactionDate,
            transaction.Amount.Amount,
            transaction.Amount.CurrencyCode);
    }

    public async Task<TransactionResponse> GetConvertedAsync(
        Guid transactionId,
        string targetCurrencyCode,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionRepository.GetByIdWithCardAsync(transactionId, cancellationToken);

        if (transaction is null)
        {
            throw new NotFoundException($"Transaction '{transactionId}' was not found.");
        }

        var conversion = await currencyConversionService.ConvertUsingHistoricalRateAsync(
            transaction.Amount,
            targetCurrencyCode,
            transaction.TransactionDate,
            cancellationToken);

        return new TransactionResponse(
            transaction.Id,
            transaction.Description,
            transaction.TransactionDate,
            conversion.OriginalAmount.Amount,
            conversion.OriginalAmount.CurrencyCode,
            conversion.ExchangeRateUsed,
            conversion.ConvertedAmount.Amount,
            conversion.ConvertedAmount.CurrencyCode);
    }
}
