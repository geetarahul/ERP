using ERP.Abstractions;
using ERP.CQRS.Exceptions;

namespace ERP.CQRS.Dispatching;

internal class CommandDispatcher(IServiceProvider serviceProvider) : ICommandDispatcher
{
    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));

        var handler = serviceProvider.GetService(handlerType);

        return handler is ICommandHandlerInvoker invoker
            ? invoker.InvokeAsync(command, cancellationToken)
            : InvokeHandlerAsync<TResult>(handlerType, handler, command, cancellationToken);
    }

    private static async Task<TResult> InvokeHandlerAsync<TResult>(
        Type handlerType,
        object? handler,
        ICommand<TResult> command,
        CancellationToken cancellationToken)
    {
        if (handler is null)
            throw new HandlerNotFoundException(handlerType);

        var method = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TResult>, TResult>.HandleAsync))!;
        var task = (Task<TResult>)method.Invoke(handler, [command, cancellationToken])!;
        return await task.ConfigureAwait(false);
    }
}

internal interface ICommandHandlerInvoker
{
    Task<TResult> InvokeAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken cancellationToken);
}