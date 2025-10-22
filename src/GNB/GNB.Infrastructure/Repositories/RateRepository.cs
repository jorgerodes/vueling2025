using GNB.Domain.Rate;

namespace GNB.Infrastructure.Repositories;

internal sealed class RateRepository : Repository<Rate, RateId>, IRateRepository
{
    public RateRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
