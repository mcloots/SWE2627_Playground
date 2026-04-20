using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Notifications
{
    internal class NotificationMessage
    {
        public string Value { get; }

        public NotificationMessage(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("The notification message cannot be empty.");

            Value = value;
        }
    }
}
