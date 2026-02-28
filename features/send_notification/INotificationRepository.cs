using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public interface INotificationRepository
    {
        List<Notification> GetNotifications();
    }
}
