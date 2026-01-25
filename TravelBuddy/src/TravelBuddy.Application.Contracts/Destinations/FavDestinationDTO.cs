using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Destinations
{
    public class FavDestinationDTO : AuditedEntityDto<Guid>
    {
        public DestinationDTO Destination { get; set; } = new DestinationDTO();

        public Guid UserId { get; set; }
    }
}
