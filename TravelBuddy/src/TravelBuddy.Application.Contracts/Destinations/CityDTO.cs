using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class CityDTO
    {
        public int id { get; set; }
        public string name { get; set; }
        public string country { get; set; }
        public string wikiDataId { get; set; }
        public string type { get; set; }
        public string city { get; set; }
        public string countryCode { get; set; }
        public string region { get; set; }
        public string regionCode { get; set; }
        public string regionWdId { get; set; }
        public int population { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
    }
}
