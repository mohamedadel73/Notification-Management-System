using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System
{
    internal class PushChannel : INotificationChannel
    {
        public string channelName => "Push";

        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Sending Push Notification to {recipient}: {message}");
        }
    }
}
