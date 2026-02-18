using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System
{
    internal class EmailChannel : INotificationChannel
    {
        public string channelName => "Email";

        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Sending Email to {recipient}: {message}");
        }
    }
}
