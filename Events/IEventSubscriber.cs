namespace Notification_Management_System.Events
{
    public interface IEventSubscriber
    {
        Task OnEventAsync(NotificationEvent e);
    }
}
