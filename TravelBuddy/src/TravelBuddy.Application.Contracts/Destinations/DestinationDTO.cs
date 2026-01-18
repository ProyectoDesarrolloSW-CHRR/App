using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Destinations
{
    public class DestinationDTO : AuditedEntityDto<Guid>
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public int Population { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Image { get; set; }

        public int ApiId { get; set; }

        public float? AvgCalification { get; set; } = 0;

        public int countCalifications { get; set; } = 0;

    }
}
