namespace ERP.Abstractions;

public interface IQuery<out TResult> : IRequest<TResult>;
