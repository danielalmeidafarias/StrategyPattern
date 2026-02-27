using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public interface INotificationStrategy
    {
        public void SendNotification(string message);
        public string GetNotificationType();
    }
}
