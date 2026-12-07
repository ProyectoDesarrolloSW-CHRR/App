using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.SearchCities;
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
        Task<List<RegionResponseDTO>> SearchRegionsAsync(string CountryCode, string? regionNamePrefix);
        Task<List<CountryResponseDTO>> SearchCountriesAsync(string partialCountryName);
        Task<PagedResultDto<DestinationDTO>> SearchCitiesAsync(SearchRequestDTO request);
        Task<PagedResultDto<CalificationResponseDTO>> GetCalifications(CalificationsRequestDTO calificationsRequestDTO);
        Task<PagedResultDto<CalificationResponseDTO>> GetCalificationListForUserAsync(PagedAndSortedResultRequestDto input);
        Task<DestinationDTO> GetDestinationByApiIdFromApi(int apiId);
        Task<CalificationDTO> CreateCalification(CreateUpdateCalificationDTO createUpdateCalificationDTO);
        Task<DestinationDTO> GetByApiIdAsync(int apiId);
        Task<CalificationAverage> GetCalificationAverageForDestinationAsync(Guid destinationId);
        Task<PagedResultDto<DestinationDTO>> GetPopularDestinationsAsync(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto);
        Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO);
        Task<FavDestinationDTO> GetDestinationFromFavList(Guid idFavDest);
        Task<FavDestinationDTO?> GetDestinationInFavouriteList(Guid idDestination);
        Task<PagedResultDto<FavDestinationDetailDTO>> GetFavDestinationsForUserAsync(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto);
        Task DeleteDestinationFromFavouriteList(Guid idFavDest);
    }
}
