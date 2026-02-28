using StrategyPattern.features.send_notification.strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification.concrete_strategies
{
    public class WhatsAppSendNotificationStrategy: INotificationStrategy
    {
        public async Task SendNotificationAsync(string message)
        {
            Console.WriteLine($"WhatsApp: {message}");
            await Task.Delay(1000);
        }
    }
}
