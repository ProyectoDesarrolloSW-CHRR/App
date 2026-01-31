using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Notifications
{
    public class CreateUpdateNotificationUserDTO
    {
        [Required]
        public Guid NotificationId { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}
