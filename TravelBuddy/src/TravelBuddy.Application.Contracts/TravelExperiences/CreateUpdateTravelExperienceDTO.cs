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
        public List<CreateUpdateTravelExperienceImageDTO> Images { get; set; } = new List<CreateUpdateTravelExperienceImageDTO>();

        [Required]
        public Guid DestinationId { get; set; }
    }
}
