// GNB.Application/Transactions/TransactionsService.cs
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Shared;
using GNB.Domain.Transaction;
using Microsoft.Extensions.Logging;

namespace GNB.Application.Transactions;

public sealed class TransactionsService
{
    private readonly ILogger<TransactionsService> _logger;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IRateRepository _rateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TransactionsService(
        ILogger<TransactionsService> logger, 
        ITransactionRepository transactionsRepository,
        IRateRepository ratesRepository,
        IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _transactionRepository = transactionsRepository;
        _rateRepository = ratesRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> ReplaceAllAsync(
        IEnumerable<TransactionDto> dtos, 
        DateTime createdAtUtc, 
        CancellationToken ct = default)
    {
        try
        {
            if (dtos is null)
            {
                _logger.LogWarning("ReplaceAllAsync(Transactions): dtos == null. Nothing done.");
                return 0;
            }

            
            var transactions = dtos.ToDomainList(createdAtUtc);

            if (transactions.Count == 0)
            {
                _logger.LogWarning("ReplaceAllAsync(Transactions): not transactions found. Old values will be kept.");
                return 0;
            }

            await _transactionRepository.DeleteAllAsync(ct);
            await _transactionRepository.AddRangeAsync(transactions, ct);

            await _unitOfWork.SaveChangesAsync(ct); // ✅ un único commit

            _logger.LogInformation("ReplaceAllAsync(Transactions):  {Count} transactions saved .", transactions.Count);
            return transactions.Count;
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "ReplaceAllAsync(Transactions): not valid domain values. {Message}", ex.Message);
            throw;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("ReplaceAllAsync(Transactions): canceled operation.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ReplaceAllAsync(Transactions): error inesperado.");
            throw;
        }
    }

    public Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken ct = default)
    {
        return _transactionRepository.GetAllAsync(ct);
    }
    public async Task<(IReadOnlyList<Transaction> TransactionsInEur, Money TotalInEur)>
    GetBySkuInEurAsync(string sku, CancellationToken ct = default)
    {
        var transactions = await _transactionRepository.GetAllAsync(ct);
        var rates = await _rateRepository.GetAllAsync(ct);

        var transactionsWithSku = transactions.Where(t => t.Sku.Value == sku).ToList();
        if (transactionsWithSku.Count == 0)
            return (Array.Empty<Transaction>(), new Money(0, Currency.Eur));

        
        var transactionsInEur = transactionsWithSku.Select(t =>
        {
            var amountInEur = ConvertToEur(t.Amount, rates);
            return Transaction.Create(t.Sku, amountInEur, t.CreatedAtUtc);
        }).ToList();

        
        var totalAmount = transactionsInEur
            .Select(t => t.Amount.Amount)
            .Sum();

        var totalMoney = new Money(totalAmount, Currency.Eur);

        return (transactionsInEur, totalMoney);
    }

    private Money ConvertToEur(Money original, IReadOnlyList<Rate> rates)
    {
        if (original.Currency == Currency.Eur)
            return original;

        // direct (example : USD→EUR)
        var direct = rates.FirstOrDefault(r => r.From == original.Currency && r.To == Currency.Eur);
        if (direct is not null)
            return new Money(original.Amount * direct.Ratio.Value, Currency.Eur);

        // is it the conversion in the opposite way? (example: EUR→USD)
        var inverse = rates.FirstOrDefault(r => r.From == Currency.Eur && r.To == original.Currency);
        if (inverse is not null)
            return new Money(original.Amount / inverse.Ratio.Value, Currency.Eur);

        // intermediate way (ex: USD→CAD→EUR)
        foreach (var rate in rates.Where(r => r.From == original.Currency))
        {
            var intermediate = ConvertToEur(
                new Money(original.Amount * rate.Ratio.Value, rate.To),
                rates
            );
            if (intermediate.Currency == Currency.Eur)
                return intermediate;
        }

        throw new InvalidOperationException($"Conversion between {original.Currency.Code} and  EUR not found.");
    }
}
