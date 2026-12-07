using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Metricas.Cities
{
    public class SearchCitiesMetricaResponseDTO
    {
        public double ResponseTimeMs { get; set; }
        public bool IsSuccess { get; set; }
        
        public DateTime CreationTime { get; set; }
        public string? CityPrefix { get; set; }
        public string? CountryPrefix { get; set; }
        public string? RegionPrefix { get; set; }

        [Range(0, int.MaxValue)]
        public int? MinPopulation { get; set; }

        public int? ApiId { get; set; }
    }
}
