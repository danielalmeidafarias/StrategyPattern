using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public class Notification(string message, string channel, int id)
    {
        private readonly int Id = id;
        public string Message { get; set; } = message;
        public string Channel { get; set; } = channel;
    }
}
