using System.Text.Json;
using System.Text.Json.Serialization;
using GNB.Application.Abstractions.Clock;
using GNB.Domain.Abstractions;
using GNB.Domain.Shared;
using GNB.Domain.Transaction;

namespace GNB.Application.Transactions;

public sealed class TransactionsImporter
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly HttpClient _httpClient;

    // Case-insensitive + allow numbers quoted as strings + flexible decimal (dot/comma)
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Converters = { new DecimalFlexibleConverter() } // accepts "22.40" and "22,40"
    };

    public TransactionsImporter(
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        HttpClient httpClient)
    {
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _httpClient = httpClient;
    }

    /// <summary>
    /// Imports transactions from a LOCAL file path. Do NOT use HttpClient here.
    /// </summary>
    public async Task ImportFromJsonAsync(string filePath, CancellationToken ct = default)
    {
        // Local file read (absolute or relative path already resolved by caller).
        var json = await File.ReadAllTextAsync(filePath, ct);
        await ImportAsync(json, ct);
    }

    /// <summary>
    /// Imports transactions from a remote URL via HttpClient.
    /// </summary>
    public async Task ImportFromUrlAsync(string url, CancellationToken ct = default)
    {
        var json = await _httpClient.GetStringAsync(url, ct);
        await ImportAsync(json, ct);
    }

    /// <summary>
    /// Parses JSON -> DTOs -> Domain and replaces existing data (DeleteAll + AddRange).
    /// </summary>
    private async Task ImportAsync(string json, CancellationToken ct)
    {
        var transactionDtos = JsonSerializer.Deserialize<List<TransactionDto>>(json, _jsonOptions)
            ?? throw new InvalidOperationException("Invalid or empty JSON.");

        var now = _dateTimeProvider.UtcNow;

        // Map DTOs to domain using your existing mapper extensions
        var transactions = transactionDtos.ToDomainList(now);

        // Replace existing data atomically
        await _transactionRepository.DeleteAllAsync(ct);
        await _transactionRepository.AddRangeAsync(transactions, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
