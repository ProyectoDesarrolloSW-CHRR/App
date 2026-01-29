using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.TravelExperiences
{
    public class KeyWordDTO : AuditedEntityDto<Guid>
    {
        public string keyWord { get; set; } = string.Empty;
    }
}
