namespace ERP.Abstractions;

public interface IQueryDispatcher
{
    Task<TResult> SendAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken cancellationToken = default);
}
