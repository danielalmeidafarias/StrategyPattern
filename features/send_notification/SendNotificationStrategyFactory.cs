using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public class SendNotificationStrategyFactory
    {
        private readonly Dictionary<string, INotificationStrategy> _strategies;

        public SendNotificationStrategyFactory(Dictionary<string, INotificationStrategy> strategies) {
            _strategies = strategies;
        }

        public INotificationStrategy GetSendNotificationStrategy(string strategy) {
            if (!string.IsNullOrEmpty(strategy)) {
                if (_strategies.ContainsKey(strategy)) { 
                    return _strategies[strategy];
                }
            }

            throw new ArgumentException($"Strategy '{strategy}' not found.");
        }
    }
}
