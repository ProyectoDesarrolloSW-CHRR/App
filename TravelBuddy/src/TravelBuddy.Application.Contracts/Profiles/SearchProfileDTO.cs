using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Profiles
{
    public class SearchProfileDTO
    {
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new PagedAndSortedResultRequestDto();

        public string? PartialUserName { get; set; }
    }
}
