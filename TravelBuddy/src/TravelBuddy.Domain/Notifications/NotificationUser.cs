using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Notifications
{
    public class NotificationUser : AuditedEntity
    {
        public Guid NotificationId { get; set; }
        public Guid UserId { get; set; }

        public bool IsRead { get; set; }
        
        protected NotificationUser() { }
        public NotificationUser(Guid userId, Guid notificationId)
        {
            UserId = userId;
            NotificationId = notificationId;
            IsRead = false;
        }

        public override object[] GetKeys()
        {
            return new object[] { UserId, NotificationId };
        }
    }
}
