using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Utils
{
    public static class DateUtils
    {
        public static double CalculateMilisecondsWithTodaysDate(DateTime startDate)
        {
            return (DateTime.UtcNow - startDate).TotalMilliseconds;
        }   
    }
}
