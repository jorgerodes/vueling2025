namespace GNB.Domain.Abstractions;

public interface IUnitOfWork // Not needed here, but I wanted to show that I know this pattern
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
