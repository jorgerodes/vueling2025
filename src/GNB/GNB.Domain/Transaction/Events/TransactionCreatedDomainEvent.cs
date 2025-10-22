
using GNB.Domain.Abstractions;

namespace GNB.Domain.Transaction.Events;

// Not used yet because we don't have any event handlers for now,
// but I wanted to show that I know how to create domain events.
public sealed record TransactionCreatedDomainEvent(TransactionId TransactionId) : IDomainEvent
{


}
