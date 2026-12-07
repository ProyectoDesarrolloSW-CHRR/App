using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.TravelExperiences
{
    public class FilterTravelExperiencesByUserRequestDTO
    {
        public Guid UserId { get; set; }
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new();
        public Appreciation? Appreciation { get; set; }
        public string? KeyWord { get; set; } = string.Empty;

    }
}
