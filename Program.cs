using Notification_Management_System.Events;
using Notification_Management_System.Manager;
using Notification_Management_System.Preferences;

namespace Notification_Management_System
{
    internal class Program
    {
        static async Task Main()
        {
            var Me = new UserPreferences("Mohamed_01", "Mohamed@gmail.com");
            Me.Enable(NotificationType.Email);
            Me.Enable(NotificationType.Push);

            var Adel = new UserPreferences("Adel_02", "0123456789");
            Adel.Enable(NotificationType.SMS);

            var manager = new NotificationManager();
            manager.RegisterUser(Me);
            manager.RegisterUser(Adel);

            var publisher = new EventPublisher();
            await publisher.Subscribe(manager);


            await publisher.PublishAsync(new NotificationEvent("Your order has been shipped"));
            await publisher.PublishAsync(new NotificationEvent("Flash sale starts now 50% off"));
        }
    }
}
