using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Notifications
{
    public class WeeklySummaryReadyEto
    {
        public Guid UserId { get; set; }
        public string Title { get; set; } = "Weekly Summary";
        public string Message { get; set; } = "Your weekly summary was sent, go check it now!";
    }
}
