using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.FavoriteDestinations
{
    public class FavDestinationDetailDTO : AuditedEntityDto<Guid>
    {
        public DestinationDTO Destination { get; set; } = new DestinationDTO();
        public Guid UserId { get; set; }
    }
}
