using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Profiles
{
    public class PublicProfileDTO : EntityDto<Guid>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? ProfilePhoto { get; set; }
        public bool ByMail { get; set; }
        public bool ByScreen { get; set; }
        public bool WeeklySummary { get; set; }
        public bool NotificationsEnabled { get; set; }
        public string? Role { get; set; }
    }
}