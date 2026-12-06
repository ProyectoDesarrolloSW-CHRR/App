using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.Metricas
{
    public class SearchCityRequest : AuditedEntity<Guid>
    {
        public string? CityPrefix { get; set; } = String.Empty;
        public string? CountryPrefix { get; set; } = String.Empty;
        public string? RegionPrefix { get; set; } = String.Empty;

        public int? MinPopulation { get; set; } = 0;

        public int? ApiId { get; set; } = 0;
    }
}
