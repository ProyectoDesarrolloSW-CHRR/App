using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.TravelExperiences
{
    public class CreateUpdateTravelExperienceImageDTO
    {
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
