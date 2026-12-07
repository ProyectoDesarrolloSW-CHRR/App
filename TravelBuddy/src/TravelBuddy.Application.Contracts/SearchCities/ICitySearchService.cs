using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.SearchCities
{
    public interface ICitySearchService
    {
        Task<List<RegionResponseDTO>> SearchRegions(string countryCode, string? regionNamePrefix);
        Task<List<CountryResponseDTO>> SearchCountries(string countryNamePrefix);
        Task<PagedResultDto<DestinationDTO>> SearchCities(SearchRequestDTO request);
        Task<DestinationDTO> SearchCityByApiId(int apiId);
    }
}
