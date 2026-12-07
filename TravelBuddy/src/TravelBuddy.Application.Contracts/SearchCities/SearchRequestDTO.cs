using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.SearchCities
{
    public class SearchRequestDTO
    {
        public PagedAndSortedResultRequestDto PagingAndSorting { get; set; } = new();
        public string? PartialCityName { get; set; }
        public string? Country { get; set; }
        public string? Region { get; set; }

        [Range(0, int.MaxValue)]
        public int? MinPopulation { get; set; }
    }
}
