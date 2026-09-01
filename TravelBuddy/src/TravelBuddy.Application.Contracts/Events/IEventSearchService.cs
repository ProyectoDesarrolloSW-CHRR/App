using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Events
{
    public interface IEventSearchService
    {
        public Task<List<EventDTO>> SearchEventsAsync(decimal latitude, decimal longitude, DateTime? startDateTime = null, DateTime? endDateTime = null);
    }
}
