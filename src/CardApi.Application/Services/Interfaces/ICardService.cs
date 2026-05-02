using CardApi.Application.Contracts;

namespace CardApi.Application.Services.Interfaces;

public interface ICardService
{
    Task<CardResponse> CreateAsync(CreateCardRequest request, CancellationToken cancellationToken);

    Task<AvailableBalanceResponse> GetAvailableBalanceAsync(
        Guid cardId,
        string targetCurrencyCode,
        CancellationToken cancellationToken);
}
