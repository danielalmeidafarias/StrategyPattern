using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public class SendNotificationUseCase
    {
        public SendNotificationUseCase(INotificationStrategy notificationStrategy) {
            _notificationStrategy = notificationStrategy;
        }

        private readonly INotificationStrategy _notificationStrategy;

        public void Execute(string message) {
            _notificationStrategy.SendNotification(message);
        }   
    }
}
