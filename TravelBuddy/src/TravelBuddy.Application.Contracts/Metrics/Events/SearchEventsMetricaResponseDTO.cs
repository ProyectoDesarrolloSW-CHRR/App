using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Metricas.Events
{
    public class SearchEventsMetricaResponseDTO
    {
        public double ResponseTimeMs { get; set; }
        public DateTime CreationTime { get; set; }
        public bool IsSuccess { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
