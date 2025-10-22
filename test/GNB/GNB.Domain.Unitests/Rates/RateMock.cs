using GNB.Domain.Rate;
using GNB.Domain.Shared;

namespace GNB.Domain.Unitests.Rates;

internal class RateMock
{
    public static readonly Currency From = Currency.Usd;
    public static readonly Currency To = Currency.Eur;
    public static readonly Ratio Ratio = new Ratio(0.85m);
    public static readonly DateTime CreatedAtUtc = DateTime.UtcNow;

}


