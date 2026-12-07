using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Metricas
{
    public class DestinationApiSearchMetrica : AuditedEntity<Guid>
    {
        public Guid SearchCityRequestId { get; set; }
        public double ResponseTimeMs { get; set; }
        public bool IsSuccess { get; set; }
    }
}
