using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Califications
{
    public class CalificationResponseDTO
    {
        public CalificationDTO Calification { get; set; } = new CalificationDTO();
        public string UserName { get; set; }
    }
}
