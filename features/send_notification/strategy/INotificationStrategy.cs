using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification.strategy
{
    public interface INotificationStrategy
    {
        public Task SendNotificationAsync(string message);
    }
}
