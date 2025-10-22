

using GNB.Domain.Transaction;
using Microsoft.EntityFrameworkCore;

namespace GNB.Infrastructure.Repositories;

internal sealed class TransactionRepository : Repository<Transaction, TransactionId>, ITransactionRepository
{
    public TransactionRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public Task<Transaction?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU cannot be null or empty.", nameof(sku));

        return DbSet.FirstOrDefaultAsync(t => t.Sku.Value == sku, ct);
    }
}
