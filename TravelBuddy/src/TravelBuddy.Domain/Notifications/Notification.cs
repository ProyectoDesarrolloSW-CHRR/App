using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Notifications
{
    public class Notification : AuditedEntity<Guid>
    {
        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public Guid DestinationId { get; set; }

        public ICollection<NotificationUser> NotificationUsers { get; set; }

        protected Notification() { }

        public Notification(Guid id, string title, string message, Guid destinationId) : base(id)
        {
            Title = title;
            Message = message;
            DestinationId = destinationId;
            NotificationUsers = new List<NotificationUser>();
        }

        public void AddNotificationUser(Guid userId)
        {
            NotificationUsers.Add(
                new NotificationUser(
                    userId,
                    Id
                )
            );
        }
    }
}
