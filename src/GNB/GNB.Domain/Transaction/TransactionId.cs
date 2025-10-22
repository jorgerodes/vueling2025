

namespace GNB.Domain.Transaction;

public record TransactionId(Guid Value)
{
    public static TransactionId New() => new(Guid.NewGuid());
}
