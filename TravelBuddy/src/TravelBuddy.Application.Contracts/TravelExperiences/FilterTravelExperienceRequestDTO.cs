using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.TravelExperiences
{
    public class FilterTravelExperienceRequestDTO
    {
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new();
        public Guid? DestinationId { get; set; } = Guid.Empty;
        public string? KeyWord { get; set; } = string.Empty;

        public Appreciation? Appreciation { get; set; } 
    }
}
