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
        public Task<PagedResultDto<DestinationDTO>> searchCitiesAsync(SearchRequestDTO request);
        public Task<PagedResultDto<CalificationResponseDTO>> GetCalifications(CalificationsRequestDTO calificationsRequestDTO);

        public Task<PagedResultDto<CalificationResponseDTO>> GetListForUserAsync(PagedAndSortedResultRequestDto input);
        public Task<DestinationDTO> GetDestinationByApiIdFromApi(int apiId);
        public Task<CalificationDTO> CreateCalification(CreateUpdateCalificationDTO createUpdateCalificationDTO);
        public Task<DestinationDTO> GetByApiIdAsync(int apiId);
        public Task<float> GetAvgCalificationByDestinationId(Guid destinationId);
        public Task<int> GetCalificationsCountByDestinationId(Guid destinationId);
        public Task<PagedResultDto<DestinationDTO>> GetPopularDestinationsAsync(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto);
        public Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO);
        public Task<FavDestinationDTO> GetDestinationFromFavList(Guid idFavDest);
        public Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid idDestination);
        public Task<PagedResultDto<FavDestinationDTO>> GetDestinationFavouriteList(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto);
        public Task DeleteDestinationFromFavouriteList(Guid idFavDest);
        public Task SendNotificationsByEmailForEvents();
    }
}
