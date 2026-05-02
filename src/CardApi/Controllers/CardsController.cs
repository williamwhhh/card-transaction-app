using CardApi.Application.Contracts;
using CardApi.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CardApi.Controllers;

[ApiController]
[Route("api/cards")]
public sealed class CardsController(ICardService cardService, ITransactionService transactionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CardResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CardResponse>> CreateCard(
        [FromBody] CreateCardRequest request,
        CancellationToken cancellationToken)
    {
        var card = await cardService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAvailableBalance), new { cardId = card.Id, currency = card.CurrencyCode }, card);
    }

    [HttpPost("{cardId:guid}/transactions")]
    [ProducesResponseType<TransactionCreatedResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TransactionCreatedResponse>> CreateTransaction(
        Guid cardId,
        [FromBody] CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionService.CreateAsync(cardId, request, cancellationToken);
        return CreatedAtAction(
            nameof(TransactionsController.GetTransaction),
            "Transactions",
            new { transactionId = transaction.Id, currency = transaction.CurrencyCode },
            transaction);
    }

    [HttpGet("{cardId:guid}/available-balance")]
    [ProducesResponseType<AvailableBalanceResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AvailableBalanceResponse>> GetAvailableBalance(
        Guid cardId,
        [FromQuery] string currency,
        CancellationToken cancellationToken)
    {
        var balance = await cardService.GetAvailableBalanceAsync(cardId, currency, cancellationToken);
        return Ok(balance);
    }
}
