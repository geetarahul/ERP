using ERP.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.CQRS.Dispatching;

internal class NotificationPublisher(IServiceProvider serviceProvider) : INotificationPublisher
{
    public async Task PublishAsync(INotification notification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(notification);

        var handlerType = typeof(INotificationHandler<>)
            .MakeGenericType(notification.GetType());

        var handlers = serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            var method = handlerType.GetMethod(
                nameof(INotificationHandler<INotification>.HandleAsync))!;

            var task = (Task)method.Invoke(
                handler,
                [notification, cancellationToken])!;

            await task.ConfigureAwait(false);
        }
    }
}
