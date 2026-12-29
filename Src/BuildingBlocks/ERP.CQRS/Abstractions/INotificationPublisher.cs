namespace ERP.Abstractions;

public interface INotificationPublisher
{
    Task PublishAsync(
        INotification notification,
        CancellationToken cancellationToken = default);
}
