using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Metricas.Events;

namespace TravelBuddy.Events
{
    public interface IEventSearchService
    {
        public Task<List<EventDTO>> SearchEventsAsync(SearchEventsRequestDTO searchEventsRequestDTO);
    }
}
