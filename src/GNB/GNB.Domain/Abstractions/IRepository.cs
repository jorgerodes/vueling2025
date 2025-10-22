

namespace GNB.Domain.Abstractions;

public interface IRepository<TEntity>
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default);
    Task DeleteAllAsync(CancellationToken ct = default);


}
