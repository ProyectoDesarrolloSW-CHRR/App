using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class CreateUpdateDestinationDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Country { get; set; }
        [Required]
        [Range(0,int.MaxValue)]
        public int Population { get; set; }
        [Required]
        [Range(-90,90)]
        public decimal Latitude { get; set; }
        [Required]
        [Range(-180,180)]
        public decimal Longitude { get; set; }
        [Required]
        [Url]
        public string Image { get; set; }
        
        [Required]
        public int ApiId { get; set; }

    }
}
