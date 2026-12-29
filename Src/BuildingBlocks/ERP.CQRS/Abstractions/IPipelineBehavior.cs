namespace ERP.Abstractions;

public delegate Task<TResult> RequestHandlerDelegate<TResult>();

public interface IPipelineBehavior<in TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    Task<TResult> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResult> next,
        CancellationToken cancellationToken = default);
}
