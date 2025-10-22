
using GNB.Domain.Rate;
using GNB.Domain.Shared;

namespace GNB.Application.Rates;

public static class RateMapper
{
    public static Rate ToDomain(this RateDto dto, DateTime createdAtUtc)
    {
        var from = Currency.FromCode((dto.From ?? string.Empty).Trim().ToUpperInvariant());
        var to = Currency.FromCode((dto.To ?? string.Empty).Trim().ToUpperInvariant());

        var ratio = new Ratio(dto.Rate);

        

        return Rate.Create(from, to, ratio, createdAtUtc);
    }

    public static IReadOnlyList<Rate> ToDomainList(
        this IEnumerable<RateDto> source, 
        DateTime createdAtUtc)
    {
        return source.Select(s => s.ToDomain(createdAtUtc)).ToList();

    }

}