using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Notifications
{
    internal class Notification
    {
        public Guid Id { get; private set; }
        public NotificationMessage NotificationMessage { get; private set; }
    }
}
