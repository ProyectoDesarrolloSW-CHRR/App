using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Destinations
{
    public class Calification : AuditedEntity<Guid>, IUserOwned
    {
        public Guid DestinationId { get; set; }
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

    }
}
