
using GNB.Domain.Abstractions;
using GNB.Domain.Shared;
using System.Numerics;

namespace GNB.Domain.Rate;

public sealed class Rate : Entity<RateId>
{

    private Rate() { }
    public Currency From { get; private set; } = Currency.None;
    public Currency To { get; private set; } = Currency.None;
    public Ratio Ratio { get; private set; } = new Ratio(0);
    public DateTime CreatedAtUtc { get; private set; } = DateTime.MinValue;

    private Rate(RateId id,Currency from, Currency to, Ratio ratio, DateTime createdAtUtc):base(id)
    {
        From = from ?? throw new ArgumentNullException(nameof(from));
        To = to ?? throw new ArgumentNullException(nameof(to));
        Ratio = ratio ?? throw new ArgumentNullException(nameof(ratio));
        CreatedAtUtc = createdAtUtc;
    }

    public static Rate Create(
        Currency from,
        Currency to,
        Ratio ratio,
        DateTime createdAtUtc
        )

    {
        if (from is null) throw new ArgumentNullException(nameof(from));
        if (to is null) throw new ArgumentNullException(nameof(to));
        if (ratio is null) throw new ArgumentNullException(nameof(ratio));

        if (from == Currency.None || to == Currency.None) 
            throw new DomainException("Currencies must be valid.");
            
        if (ratio.Value <= 0) 
            throw new DomainException("Rate value must be > 0.");

        return new Rate(RateId.New(), from, to, ratio, createdAtUtc);
    }

    public override string ToString() => $"{From} → {To} = {Ratio.Value}";
}
