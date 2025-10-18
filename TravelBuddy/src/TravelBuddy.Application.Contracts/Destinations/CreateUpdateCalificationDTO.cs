using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class CreateUpdateCalificationDTO
    {
        public Guid UserId { get; set; }
        public Guid DestinationId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
