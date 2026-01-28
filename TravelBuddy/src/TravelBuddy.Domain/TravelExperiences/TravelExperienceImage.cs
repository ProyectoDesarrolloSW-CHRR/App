using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperienceImage : AuditedEntity<Guid>
    {
        public Guid TravelExperienceId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}
