using StrategyPattern.features.send_notification.strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification.concrete_strategies
{
    public class SMSNotificationStrategy: INotificationStrategy
    {
        public async Task SendNotificationAsync(string message)
        {
            Console.WriteLine($"SMS: {message}");
            await Task.Delay(1000);
        }

    }
}
