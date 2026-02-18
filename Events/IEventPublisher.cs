namespace Notification_Management_System.Events
{
    public interface IEventPublisher
    {
        Task Subscribe(IEventSubscriber subscriber);
        Task Unsubscribe(IEventSubscriber subscriber);
        Task PublishAsync(NotificationEvent e);
    }
}
