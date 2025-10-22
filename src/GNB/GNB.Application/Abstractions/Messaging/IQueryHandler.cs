namespace GNB.Application.Abstractions.Messaging;

// Marker interface for read-only query handlers
public interface IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}