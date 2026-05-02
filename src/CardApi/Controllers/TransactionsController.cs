using CardApi.Application.Contracts;
using CardApi.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CardApi.Controllers;

[ApiController]
[Route("api/transactions")]
public sealed class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [HttpGet("{transactionId:guid}")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<TransactionResponse>> GetTransaction(
        Guid transactionId,
        [FromQuery] string currency,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionService.GetConvertedAsync(transactionId, currency, cancellationToken);
        return Ok(transaction);
    }
}
