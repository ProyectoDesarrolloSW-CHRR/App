using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public interface ICitySearchService
    {
        Task<List<DestinationDTO>> SearchCities(SearchByNameRequestDTO request);
    }
}
