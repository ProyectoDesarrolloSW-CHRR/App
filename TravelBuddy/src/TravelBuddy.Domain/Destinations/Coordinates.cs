using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Values;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TravelBuddy.Destinations
{
    public class Coordinates : ValueObject
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        private Coordinates() {}

        public Coordinates(decimal latitude,decimal longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Latitude;
            yield return Longitude;
        }
    }
}
