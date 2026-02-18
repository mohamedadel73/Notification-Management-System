using Notification_Management_System.Events;
using Notification_Management_System.Preferences;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System.Manager
{
    internal class NotificationManager : IEventSubscriber
    {
        private readonly List<UserPreferences> _users = new();

        public void RegisterUser(UserPreferences user) => _users.Add(user);

        
        public async Task OnEventAsync(NotificationEvent e)
        {
            Console.WriteLine($"\n Event triggered at {e.OccuredAt:T}: \"{e.Message}\"");
            await NotifyAllAsync(e.Message);
        }

        public async Task NotifyAllAsync(string message)
        {
            var tasks = _users.Select(user => NotifyUserAsync(user, message));
            await Task.WhenAll(tasks);
        }

        public async Task NotifyUserAsync(UserPreferences user, string message)
        {
            Console.WriteLine($"\n Notifying User: {user.UserId}");

            if (!user.EnabledChannels.Any())
            {
                Console.WriteLine("   No channels enabled.");
                return;
            }

            var channelTasks = user.EnabledChannels.Select(async channelType =>
            {
                var channel = NotificationFactory.Create(channelType);
                await Task.Run(() => channel.SendNotification(user.Recipient, message));
            });

            await Task.WhenAll(channelTasks);
        }
    }

}
