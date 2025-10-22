namespace GNB.Domain.Transaction.Exceptions;

public sealed  class TransactionNotFoundException: Exception
{
    public TransactionNotFoundException(string sku): base($"No transaction found with SKU '{sku}'.") { }
}
