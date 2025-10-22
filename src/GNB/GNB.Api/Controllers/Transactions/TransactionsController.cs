using GNB.Api.Contracts;
using GNB.Api.Contracts.Transactions;
using GNB.Application.Transactions;
using Microsoft.AspNetCore.Mvc;

namespace GNB.Api.Controllers.Transactions;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionsService _transactionsService;

    public TransactionsController(TransactionsService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TransactionResponseDto>>> GetAll(CancellationToken ct)
    {
        var txs = await _transactionsService.GetAllAsync(ct);

        var dto = txs
            .OrderBy(t => t.Sku.Value).ThenBy(t => t.CreatedAtUtc)
            .Select(t => new TransactionResponseDto(
                Sku: t.Sku.Value,
                Amount: t.Amount.Amount,              
                Currency: t.Amount.Currency.Code,     
                CreatedAtUtc: t.CreatedAtUtc,
                Id: t.Id.Value
            ))
            .ToList();

        return Ok(dto);
    }

    [HttpGet("{sku}/eur")]
    public async Task<ActionResult<ProductTransactionsInEurResponseDto>> GetBySkuInEur(string sku, CancellationToken ct)
    {
     
        var (transactionsInEur, totalEurMoney) = await _transactionsService.GetBySkuInEurAsync(sku, ct);

        var items = transactionsInEur
            .OrderBy(t => t.CreatedAtUtc)
            .Select(t => new TransactionInEurItem(
                AmountEur: t.Amount.Amount,    
                CreatedAtUtc: t.CreatedAtUtc,
                Id: t.Id.Value
            ))
            .ToList();

        var response = new ProductTransactionsInEurResponseDto(
            Sku: (sku ?? string.Empty).Trim().ToUpperInvariant(),
            Items: items,
            TotalEur: totalEurMoney.Amount,         
            Currency: totalEurMoney.Currency.Code   
        );

        return Ok(response);
    }
}
