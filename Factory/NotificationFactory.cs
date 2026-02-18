namespace Notification_Management_System
{
    public static class NotificationFactory
    {
        public static INotificationChannel Create(NotificationType channelType)
        {
            return channelType switch
            {
                NotificationType.Email => new EmailChannel(),
                NotificationType.SMS => new SmsChannel(),
                NotificationType.Push => new PushChannel(),
                _ => throw new ArgumentException("Invalid channel type")
            };
        }
    }
}
