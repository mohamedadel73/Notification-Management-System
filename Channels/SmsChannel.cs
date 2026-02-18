using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System
{
    internal class SmsChannel : INotificationChannel
    {
        public string channelName => "SMS";

        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Sending SMS to {recipient}: {message}");
        }
    }
}
