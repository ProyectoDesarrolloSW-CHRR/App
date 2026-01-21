using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Destinations
{
    public class CalificationDTO : AuditedEntityDto<Guid>
    {
        public Guid DestinationId { get; set; }
        public Guid UserId { get; set; }

        public string UserName { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
