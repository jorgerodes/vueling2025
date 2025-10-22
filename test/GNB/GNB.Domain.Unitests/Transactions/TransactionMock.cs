using GNB.Domain.Transaction;
using GNB.Domain.Shared;

namespace GNB.Domain.Unitests.Transactions
    ;

internal class TransactionMock
{
    public static readonly Sku Sku = new Sku("T2006");
    public static readonly Money Amount = new Money(10.00m, new Currency("USD"));

    public static readonly DateTime CreatedAtUtc = DateTime.UtcNow;

}


