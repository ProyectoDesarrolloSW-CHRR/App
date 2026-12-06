using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Metricas.Cities
{
    public class DestinationApiSearchMetricaSummaryDTO
    {
        public double AverageResponseTimeMs { get; set; }
        public int TotalSearches { get; set; }
        public int FailedSearches { get; set; }
        public PagedResultDto<SearchCitiesMetricaResponseDTO> SearchCitiesRequests { get; set; } = new();
    }
}
