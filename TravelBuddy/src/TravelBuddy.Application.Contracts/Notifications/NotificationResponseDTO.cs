using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Notifications
{
    public class NotificationResponseDTO : AuditedEntityDto<Guid>
    {
        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public Guid DestinationId { get; set; }

        public Guid NotificationId { get; set; }

        public bool IsRead { get; set; }
    }
}
