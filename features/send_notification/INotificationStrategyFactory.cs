using StrategyPattern.features.send_notification.strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public interface INotificationStrategyFactory
    {
        public INotificationStrategy GetNotificationStrategy(string strategy);
    }
}
