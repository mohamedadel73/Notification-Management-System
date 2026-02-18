using Notification_Management_System.Events;

namespace Notification_Management_System
{
    public class EventPublisher : IEventPublisher
    {
        private readonly List<IEventSubscriber> _subscribers = new();

        public Task Subscribe(IEventSubscriber subscriber)
        {
            _subscribers.Add(subscriber);
            return Task.CompletedTask;
        }

        public Task Unsubscribe(IEventSubscriber subscriber)
        {
            _subscribers.Remove(subscriber);
            return Task.CompletedTask;
        }

        public async Task PublishAsync(NotificationEvent e)
        {
            
            var tasks = _subscribers.Select(sub => sub.OnEventAsync(e));
            await Task.WhenAll(tasks);
        }

       
    }
}
