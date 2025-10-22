using GNB.Domain.Abstractions;

namespace GNB.Domain.Transaction;

public interface ITransactionRepository: IRepository<Transaction>
{
    Task<Transaction?> GetBySkuAsync(string sku, CancellationToken ct = default);
}
