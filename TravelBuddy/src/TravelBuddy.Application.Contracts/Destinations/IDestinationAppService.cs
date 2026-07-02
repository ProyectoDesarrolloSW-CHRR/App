using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Destinations
{
    public interface IDestinationAppService :
        ICrudAppService<
            DestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateDestinationDTO>
    {
        public Task<List<RegionResponseDTO>> searchRegionsAsync(string CountryCode, string? regionNamePrefix);
        public Task<List<CountryResponseDTO>> searchCountriesAsync(string partialCountryName);
        public Task<List<DestinationDTO>> searchCitiesAsync(SearchRequestDTO request);

        public Task<List<DestinationDTO>> GetPopularDestinationsAsync(int maxResultCount);
        public Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO);

        public Task SendNotificationsByEmailForEvents();
    }
}
