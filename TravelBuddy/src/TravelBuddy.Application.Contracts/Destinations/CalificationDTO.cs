using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class CalificationDTO
    {
        [Range(1, 5)]
        public int Rating;

        [MaxLength(255)]
        public string? Comment;
    }
}
