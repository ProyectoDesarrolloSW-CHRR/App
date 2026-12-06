using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.SearchCities
{
    public class CityDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string WikiDataId { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string RegionCode { get; set; } = string.Empty;
        public string RegionWdId { get; set; } = string.Empty;
        public int Population { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}
