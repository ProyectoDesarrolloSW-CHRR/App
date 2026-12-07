using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Metricas.Cities
{
    public class CreateDestinationApiSearchMetricaDTO
    {
        public SearchCitiesRequestDTO? SearchCitiesRequest { get; set; } = new();

        [Required]
        public double ResponseTimeMs { get; set; }

        [Required]
        public bool IsSuccess { get; set; }
    }
}
