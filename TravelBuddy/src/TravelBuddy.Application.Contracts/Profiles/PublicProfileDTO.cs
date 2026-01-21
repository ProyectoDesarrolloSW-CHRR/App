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
    }
}