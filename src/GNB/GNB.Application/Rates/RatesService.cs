
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using Microsoft.Extensions.Logging;

namespace GNB.Application.Rates;

public sealed class RatesService
{
    private readonly ILogger<RatesService> _logger;
    private readonly IRateRepository _rateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RatesService(
        ILogger<RatesService> logger,
        IRateRepository rateRepository,
        IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _rateRepository = rateRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    ///  Replaces all existing rates with the provided collection of RateDto
    /// </summary>
    public async Task<int> ReplaceAllAsync(
        IEnumerable<RateDto> dtos,
        DateTime? createdAtUtc = null,
        CancellationToken ct = default)
    {
        try
        {
            if (dtos is null)
            {
                _logger.LogWarning("ReplaceAllAsync(Transactions): dtos == null. Nothing done");
                return 0;
            }

            var when = createdAtUtc ?? DateTime.UtcNow;

            var rates = dtos.ToDomainList(when);

            if (rates.Count == 0)
            {
                _logger.LogWarning("ReplaceAllAsync(Rates): not rates found. Old values will be kept");
                return 0;
            }

            await _rateRepository.DeleteAllAsync(ct);
            await _rateRepository.AddRangeAsync(rates, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("ReplaceAllAsync(Rates): {Count} rates saved.", rates.Count);
            return rates.Count;


        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "ReplaceAllAsync(Rates): not valid domain values. {Message}", ex.Message);
            throw;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("ReplaceAllAsync(Rates): canceled operation.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ReplaceAllAsync(Rates): Unexpected error.");
            throw;
        }
    }

    public Task<IReadOnlyList<Rate>> GetAllAsync(CancellationToken ct = default)
    {
        return _rateRepository.GetAllAsync(ct);
    }
}
