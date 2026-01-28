using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperienceImageDTO : AuditedEntityDto<Guid>
    {
        public string ImageUrl { get; set; } = string.Empty;
    }
}
