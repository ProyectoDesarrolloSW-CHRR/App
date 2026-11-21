using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.FavoriteDestinations
{
    public class FavDestination : AuditedEntity<Guid>, IUserOwned
    {
        public Guid UserId { get; set; }
        public Guid DestinationId { get; set; }
    }
}
