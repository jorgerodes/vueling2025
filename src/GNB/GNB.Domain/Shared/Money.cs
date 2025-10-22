

using GNB.Domain.Abstractions;

namespace GNB.Domain.Shared;

public record Money(decimal Amount, Currency Currency)
{

    public static Money operator +(Money first, Money second)
    {
        if (first.Currency != second.Currency)
        {
            throw new DomainException("Cannot add money with different currency.");
        }
        return new Money(first.Amount + second.Amount, first.Currency);
    }

    public static Money Zero() => new Money(0, Currency.None);
    public static Money Zero(Currency currency) => new Money(0, currency);
    public bool IsZero => this == Zero(Currency);
};