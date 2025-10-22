using GNB.Domain.Rate;
using GNB.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GNB.Infrastructure.Configurations;

internal class RateConfiguration : IEntityTypeConfiguration<Rate>
{
    public void Configure(EntityTypeBuilder<Rate> builder)
    {
        builder.ToTable("rates");
        builder.HasKey(rate  => rate.Id);
        builder.Property(rate => rate.Id)
        .HasConversion(rateId => rateId!.Value, value => new RateId(value));

        builder.Property(rate => rate.From)
                   .HasConversion(
                       currency => currency.Code,
                       code => Currency.FromCode(code)
                   );

        builder.Property(rate => rate.To)
                   .HasConversion(
                       currency => currency.Code,
                       code => Currency.FromCode(code)
                   );

        builder.OwnsOne(rate => rate.Ratio, ratio =>
        {
            ratio.Property(r => r.Value);
                 
        });
    }
}
