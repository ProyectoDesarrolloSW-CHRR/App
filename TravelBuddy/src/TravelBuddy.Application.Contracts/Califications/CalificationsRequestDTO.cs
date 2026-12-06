using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Califications
{
    public class CalificationsRequestDTO
    {
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new PagedAndSortedResultRequestDto();
        public Guid DestinationId { get; set; }

    }
}
