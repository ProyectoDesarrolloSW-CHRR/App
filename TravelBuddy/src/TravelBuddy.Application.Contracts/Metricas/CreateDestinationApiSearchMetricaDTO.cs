using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Metricas
{
    public class CreateDestinationApiSearchMetricaDTO
    {
        [Required]
        public double ResponseTimeMs { get; set; }
        
        [Required]
        public bool IsSuccess { get; set; }
    }
}
