using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperienceImage : AuditedEntity<Guid>
    {
        public Guid TravelExperienceId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        protected TravelExperienceImage() { }
        
        internal TravelExperienceImage(Guid id, string imageUrl)
            : base(id)
        {
            ImageUrl = imageUrl;
        }
    }
}