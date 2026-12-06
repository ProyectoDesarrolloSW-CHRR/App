using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Califications
{
    public class CreateUpdateCalificationDTO
    {

        [Required]
        public Guid DestinationId { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        [MaxLength(255)]
        public string? Comment { get; set; }
    }
}
