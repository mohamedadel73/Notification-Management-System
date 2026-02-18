using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System.Events
{
    public class NotificationEvent
    {
        public string Message { get; set; }
        public DateTime OccuredAt { get; set; } = DateTime.Now;
        public NotificationEvent(string message)
        {
            Message = message;
        }


    }
}
