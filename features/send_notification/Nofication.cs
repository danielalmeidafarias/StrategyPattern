using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public class Nofication(string message)
    {
        private readonly string _message = message;

        public string GetMessage() {
            return _message;
        }
    }
}
