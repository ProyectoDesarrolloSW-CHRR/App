using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Notifications
{
    public class NotificationCreatedEto
    {
        public Guid UserId { get; set; }
        public NotificationResponseDTO Notification { get; set; } = new();
    }
}
