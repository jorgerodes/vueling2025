


using GNB.Domain.Shared;
using GNB.Domain.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GNB.Infrastructure.Configurations;

internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(t  => t.Id);
        builder.Property(t => t.Id)
        .HasConversion(t => t.Value, value => new TransactionId(value));

        builder.Property(t => t.Sku)
            .HasConversion(
                sku => sku.Value,
                value => new Sku(value)
            );

        builder.OwnsOne(t => t.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("amount");

            money.Property(m => m.Currency)
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code)
                )
                .HasColumnName("currency");
        });


    }
}
