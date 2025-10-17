using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class SearchByNameResponseDTO
    {
        public List<CityDTO> Cities { get; set; } = new();
    }
}
