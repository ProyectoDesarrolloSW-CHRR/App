using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Metricas.Events
{
    public class EventsApiSearchMetrica : AuditedEntity<Guid>
    {
        public Guid SearchEventRequestId { get; set; }
        public double ResponseTimeMs { get; set; }
        public bool IsSuccess { get; set; }
    }
}
