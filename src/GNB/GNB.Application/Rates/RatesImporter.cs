using System.Text.Json;
using System.Text.Json.Serialization;
using GNB.Application.Abstractions.Clock;
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Shared;

namespace GNB.Application.Rates;

public sealed class RatesImporter
{
    private readonly IRateRepository _rateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly HttpClient _httpClient;

    // ⬅️ CHANGE: options allow numbers in strings
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString // ⬅️ CHANGE
    };

    // ⬅️ CHANGE: register flexible decimal converter (accepts "0,89" and "0.89")
    static RatesImporter()
    {
        _jsonOptions.Converters.Add(new DecimalFlexibleConverter()); // ⬅️ CHANGE
    }

    public RatesImporter(
        IRateRepository rateRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        HttpClient httpClient)
    {
        _rateRepository = rateRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _httpClient = httpClient;
    }

    /// <summary>Imports from a LOCAL file path (no HttpClient).</summary>
    public async Task ImportFromJsonAsync(string filePath, CancellationToken ct = default)
    {
        var json = await File.ReadAllTextAsync(filePath, ct); // ⬅️ CHANGE (read from disk)
        await ImportAsync(json, ct);
    }

    /// <summary>Imports from a remote URL (HttpClient).</summary>
    public async Task ImportFromUrlAsync(string url, CancellationToken ct = default)
    {
        var json = await _httpClient.GetStringAsync(url, ct);
        await ImportAsync(json, ct);
    }

    private async Task ImportAsync(string json, CancellationToken ct)
    {
        var dtos = JsonSerializer.Deserialize<List<RateDto>>(json, _jsonOptions) // ⬅️ CHANGE (use options)
                   ?? throw new InvalidOperationException("Invalid or empty JSON.");

        var now = _dateTimeProvider.UtcNow;
        var rates = dtos.ToDomainList(now); // usa tu RateMapper existente

        await _rateRepository.DeleteAllAsync(ct);
        await _rateRepository.AddRangeAsync(rates, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
