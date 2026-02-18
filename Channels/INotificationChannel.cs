using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System
{
    public interface INotificationChannel
    {
        string channelName { get; }
        void SendNotification(string message, string recipient);

    }
}
