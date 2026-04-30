using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Notifications
{
    public class Notification
    {
        public Guid Id { get; private set; }
        public NotificationMessage NotificationMessage { get; private set; }
    }
}
