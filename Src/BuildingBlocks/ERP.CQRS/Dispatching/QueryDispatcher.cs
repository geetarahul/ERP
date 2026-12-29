using ERP.Abstractions;
using ERP.CQRS.Exceptions;

namespace ERP.CQRS.Dispatching;

internal class QueryDispatcher(IServiceProvider serviceProvider) : IQueryDispatcher
{
    public Task<TResult> SendAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));

        var handler = serviceProvider.GetService(handlerType);

        return InvokeHandlerAsync<TResult>(handlerType, handler, query, cancellationToken);
    }

    private static async Task<TResult> InvokeHandlerAsync<TResult>(Type handlerType, object? handler, IQuery<TResult> query, CancellationToken cancellationToken)
    {
        if (handler is null)
            throw new HandlerNotFoundException(handlerType);

        var method = handlerType.GetMethod(nameof(IQueryHandler<IQuery<TResult>, TResult>.HandleAsync))!;
        var task = (Task<TResult>)method.Invoke(handler, [query, cancellationToken])!;
        return await task.ConfigureAwait(false);
    }
}
