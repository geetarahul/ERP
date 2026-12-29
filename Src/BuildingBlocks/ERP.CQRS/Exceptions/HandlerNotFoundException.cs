namespace ERP.CQRS.Exceptions;

public sealed class HandlerNotFoundException(Type requestType) : InvalidOperationException($"No CQRS handler was registered for request type '{requestType.FullName}'");
