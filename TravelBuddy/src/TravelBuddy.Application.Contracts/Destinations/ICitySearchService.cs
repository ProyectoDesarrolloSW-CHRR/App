using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Destinations
{
    public interface ICitySearchService
    {
        Task<List<RegionResponseDTO>> searchRegions(string CountryCode, string? regionNamePrefix);
        Task<List<CountryResponseDTO>> searchCountries(string countryNamePrefix);
        Task<PagedResultDto<DestinationDTO>> SearchCities(SearchRequestDTO request);

        Task<DestinationDTO> searchCityByApiId(int apiId);
    }
}
