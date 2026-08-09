using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using TravelBuddy.TravelExperiences;

namespace TravelBuddy.Controllers
{
    public class CreateUpdateTravelExperienceForm
    {
        public string? Comment { get; set; }
        public Appreciation Appreciation { get; set; }
        public Guid DestinationId { get; set; }
        public List<string> KeyWords { get; set; } = new();
        public List<IFormFile> Files { get; set; } = new();

        public List<Guid> ExistingImageIds { get; set; } = new();
    }
}