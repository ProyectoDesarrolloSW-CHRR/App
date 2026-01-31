using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperienceDTO : AuditedEntityDto<Guid>
    {
        public Guid UserId { get; set; }
        public Guid DestinationId { get; set; }

        public string AppreciationText { get; set; } = string.Empty;
        public List<TravelExperienceImageDTO> Images { get; set; } = new List<TravelExperienceImageDTO>();

        public List<KeyWordDTO> KeyWords { get; set; } = new List<KeyWordDTO>();
        public string? Comment { get; set; }
    }
}