using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_Management_System.Preferences
{
    public class UserPreferences
    {
        public string UserId { get; set; }
        public string Recipient { get; set; }
        public List<NotificationType> EnabledChannels { get; set; } = new List<NotificationType>();
        public UserPreferences(string userId,string recipient) 
        {
            UserId = userId;
            Recipient = recipient;
        }
        public void Enable(NotificationType type) => EnabledChannels.Add(type);
        public void Disable(NotificationType type) => EnabledChannels.Remove(type);
    }
}

