using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Profiles
{
    public class UpdateProfileDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool NotificationsEnabled { get; set; } = false;
        public bool ByMail { get; set; } = false;
        public bool ByScreen { get; set; } = false;
        public bool WeeklySummary { get; set; } = false;
    }
}
