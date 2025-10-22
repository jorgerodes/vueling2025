using GNB.Api.Contracts.Rates;
using GNB.Application.Rates;
using Microsoft.AspNetCore.Mvc;

namespace GNB.Api.Controllers.Rates;

[ApiController]
[Route("api/rates")]
public class RatesController : ControllerBase
{
    private readonly RatesService _ratesService;

    public RatesController(RatesService ratesService)
    {
        _ratesService = ratesService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RateResponseDto>>> GetRates(CancellationToken ct)
    {
        var rates = await _ratesService.GetAllAsync(ct);

var dto = rates
    .OrderBy(r => r.From.Code).ThenBy(r => r.To.Code)
    .Select(r => new RateResponseDto(r.From.Code, r.To.Code, r.Ratio.Value / 100m))
    .ToList();


        return Ok(dto);
    }
}
