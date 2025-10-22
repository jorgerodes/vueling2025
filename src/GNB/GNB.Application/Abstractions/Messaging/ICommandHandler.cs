namespace GNB.Application.Abstractions.Messaging;

// Marker interface for write command handlers
public interface ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}