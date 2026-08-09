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

        public List<string> KeyWords { get; set; } = new();

        [Required]
        public Guid DestinationId { get; set; }

        public List<ImageUploadInput> Images { get; set; } = new();

        public List<Guid>? ExistingImageIds { get; set; } = new();
    }
}