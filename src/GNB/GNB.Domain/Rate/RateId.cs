

namespace GNB.Domain.Rate;
public record  RateId(Guid Value)
{
    public static RateId New() => new(Guid.NewGuid());
}
