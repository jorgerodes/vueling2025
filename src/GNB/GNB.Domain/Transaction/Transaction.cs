
using GNB.Domain.Abstractions;
using GNB.Domain.Shared;
using GNB.Domain.Transaction.Events;

namespace GNB.Domain.Transaction;

public sealed class Transaction : Entity<TransactionId>
{
    
    private Transaction() { }
    public Sku Sku { get; private set; }
    public Money Amount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.MinValue;

    private Transaction(
                TransactionId id,
                Sku sku, 
                Money amount,
                DateTime createdAtUtc) : base(id)
    {
        Sku = sku ?? throw new ArgumentNullException(nameof(sku));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        CreatedAtUtc = createdAtUtc;
    }

    public static Transaction Create(
        Sku sku,
        Money amount,
        DateTime createdAtUtc)
    {
        if (sku is null)
            throw new ArgumentNullException(nameof(sku));

        if (string.IsNullOrWhiteSpace(sku.Value))
            throw new DomainException("Sku is required.");

        if (amount is null)
            throw new ArgumentNullException(nameof(amount));

        if (amount.Currency == Currency.None || string.IsNullOrWhiteSpace(amount.Currency.Code))
            throw new DomainException("Transaction amount must have a valid currency.");


        var transaction = new Transaction(TransactionId.New(),sku, amount, createdAtUtc);

        transaction.RaiseDomainEvent(new TransactionCreatedDomainEvent(transaction.Id)); //domain event publishing (not used yet)

        return transaction;


    }
}

