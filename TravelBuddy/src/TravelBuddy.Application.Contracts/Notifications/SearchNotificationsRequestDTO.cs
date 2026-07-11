using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Notifications
{
    public class SearchNotificationsRequestDTO
    {
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new PagedAndSortedResultRequestDto();

        public Guid UserId { get; set; }
    }
}
