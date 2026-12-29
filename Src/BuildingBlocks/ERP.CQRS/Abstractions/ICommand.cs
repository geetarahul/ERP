namespace ERP.Abstractions;

public interface ICommand<out TResult> : IRequest<TResult>;
