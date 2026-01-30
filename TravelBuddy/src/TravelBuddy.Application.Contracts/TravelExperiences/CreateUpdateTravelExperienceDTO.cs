using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.TravelExperiences
{
    public class CreateUpdateTravelExperienceDTO
    {
        public string? Comment { get; set; }

        [Required]
        public Appreciation Appreciation { get; set; }
        public List<string> Images { get; set; } = new List<string>();

        public List<string> KeyWords { get; set; } = new List<string>();

        [Required]
        public Guid DestinationId { get; set; }
    }
}