using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Metricas.Events
{
    public class SearchEventRequest : AuditedEntity<Guid>
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
