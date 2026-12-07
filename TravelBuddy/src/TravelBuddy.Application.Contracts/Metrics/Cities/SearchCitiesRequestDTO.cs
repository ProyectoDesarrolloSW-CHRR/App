using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Metricas.Cities
{
    public class SearchCitiesRequestDTO
    {
        public string? CityPrefix { get; set; }
        public string? CountryPrefix { get; set; }
        public string? RegionPrefix { get; set; }

        [Range(0, int.MaxValue)]
        public int? MinPopulation { get; set; }

        public int? ApiId { get; set; }
    }
}
