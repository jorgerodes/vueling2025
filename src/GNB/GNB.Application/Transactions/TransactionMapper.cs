
using GNB.Application.Rates;
using GNB.Domain.Rate;
using GNB.Domain.Shared;
using GNB.Domain.Transaction;
namespace GNB.Application.Transactions;

public static class TransactionMapper
{
    public static Transaction ToDomain(this TransactionDto dto, DateTime createdAtUtc)
    {
        var sku = new Sku((dto.Sku ?? string.Empty).Trim().ToUpperInvariant());
        var currency = Currency.FromCode((dto.Currency ?? string.Empty).Trim().ToUpperInvariant());
        var money = new Money(dto.Amount, currency);

       
        return Transaction.Create(sku, money, createdAtUtc);
    }

    public static IReadOnlyList<Transaction> ToDomainList(
    this IEnumerable<TransactionDto> source,
    DateTime createdAtUtc)
    {
        return source.Select(s => s.ToDomain(createdAtUtc)).ToList();

    }
}
