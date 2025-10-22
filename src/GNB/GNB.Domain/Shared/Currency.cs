

using GNB.Domain.Abstractions;

namespace GNB.Domain.Shared;

public record Currency
{
    public static readonly Currency Usd = new("USD");
    public static readonly Currency Eur = new("EUR");
    public static readonly Currency Cad = new("CAD");
    public static readonly Currency Aud = new("AUD");
    public static readonly Currency None = new("");

    public Currency(string code) => Code = code.ToUpperInvariant();

    public string Code { get; }

    public static readonly IReadOnlyList<Currency> All = new[]
    {
        Usd,
        Eur,
        Cad,
        Aud
    };

    public static Currency FromCode(string code)
    {
        return All.FirstOrDefault(c => c.Code == code) ??
            throw new DomainException($"Currency with code  '{code}' not found.");
    }

    public override string ToString() => Code;

}
