using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TravelBuddy.Destinations
{
    public class DestinationAppService :
        CrudAppService<
            Destination,
            DestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateDestinationDTO>,
        IDestinationAppService
    {
        private readonly ICitySearchService _citySearchService;
        public DestinationAppService(IRepository<Destination,Guid> repository, ICitySearchService citySearchService)
            : base(repository)
        {
            _citySearchService = citySearchService;
        }

        public async Task<List<RegionResponseDTO>> searchRegionsAsync(string CountryCode, string? regionNamePrefix)
        {
            return await _citySearchService.searchRegions(CountryCode, regionNamePrefix);
        }

        public async Task<List<CountryResponseDTO>> searchCountriesAsync(string countryNamePrefix)
        {
            return await _citySearchService.searchCountries(countryNamePrefix);
        }

        public async Task<List<DestinationDTO>> searchCitiesAsync(SearchRequestDTO request)
        {
            return await _citySearchService.SearchCities(request);
        }
    }
}
