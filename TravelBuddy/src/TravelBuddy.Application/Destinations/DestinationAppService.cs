using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using TravelBuddy.Errors;
using TravelBuddy.Events;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.Notifications;
using TravelBuddy.Profiles;
using TravelBuddy.SearchCities;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using IProfileAppService = TravelBuddy.Profiles.IProfileAppService;

namespace TravelBuddy.Destinations
{
    [Authorize]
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
        private readonly ICalificationService _calificationService;
        private readonly IProfileAppService _profileAppService;
        private readonly IRepository<Destination, Guid> _repository;
        private readonly IRepository<Calification, Guid> _calificationRepository;
        private readonly IFavDestinationService _favDestinationService;
        public DestinationAppService(
            IRepository<Destination, Guid> repository,
            ICitySearchService citySearchService,
            ICalificationService calificationService,
            IProfileAppService profileAppService,
            IRepository<Calification, Guid> calificationRepository,
            IFavDestinationService favDestinationService
        ) : base(repository)
        {
            _repository = repository;
            _citySearchService = citySearchService;
            _calificationService = calificationService;
            _profileAppService = profileAppService;
            _calificationRepository = calificationRepository;
            _favDestinationService = favDestinationService;
        }
        public override async Task<DestinationDTO> CreateAsync(CreateUpdateDestinationDTO createUpdateDestinationDTO)
        {
            try {
                var existing = await GetByApiIdAsync(createUpdateDestinationDTO.ApiId);
                return existing;
            } catch (EntityNotFoundException) {
                var dest = ObjectMapper.Map<CreateUpdateDestinationDTO, Destination>(createUpdateDestinationDTO);
                var createdDest = await _repository.InsertAsync(dest);
                return ObjectMapper.Map<Destination, DestinationDTO>(createdDest);
            }
        }
        public async Task<List<RegionResponseDTO>> SearchRegionsAsync(string CountryCode, string? regionNamePrefix)
        {
            return await _citySearchService.SearchRegions(CountryCode, regionNamePrefix);
        }
        public async Task<List<CountryResponseDTO>> SearchCountriesAsync(string countryNamePrefix)
        {
            return await _citySearchService.SearchCountries(countryNamePrefix);
        }
        public async Task<PagedResultDto<DestinationDTO>> SearchCitiesAsync(SearchRequestDTO request)
        {
            var pagedResult = await _citySearchService.SearchCities(request);

            foreach (var dest in pagedResult.Items)
            {
                var existing = await Repository.FirstOrDefaultAsync(d =>
                    d.ApiId == dest.ApiId
                );
                if (existing != null)
                {
                    var calResponse = await _calificationService.GetCalificationAverageForDestination(existing.Id);

                    dest.AvgCalification = calResponse.Average;
                    dest.CountCalifications = calResponse.TotalCount;
                }
            }

            return pagedResult;
        }
        public async Task<PagedResultDto<CalificationResponseDTO>> GetCalifications(CalificationsRequestDTO calificationsRequestDTO)
        {
            var result = new PagedResultDto<CalificationResponseDTO>();

            var califications = await _calificationService.GetCalificationsByDestinationIdAsync(calificationsRequestDTO);

            var calificationsResponseList = new List<CalificationResponseDTO>();

            foreach (var cal in califications.Items)
            {
                var user = await _profileAppService.GetProfileAsync(cal.UserId);
                var newCalReponse = new CalificationResponseDTO
                {
                    Calification = cal,
                    UserName = user.UserName,
                };
                calificationsResponseList.Add(newCalReponse);
            }

            return new PagedResultDto<CalificationResponseDTO>
            {
                TotalCount = califications.TotalCount,
                Items = calificationsResponseList
            };
        }
        public async Task<PagedResultDto<CalificationResponseDTO>> GetCalificationListForUserAsync(PagedAndSortedResultRequestDto input)
        {
            var result = new PagedResultDto<CalificationResponseDTO>();

            var califications = await _calificationService.GetListForUser(input);

            var calificationsResponseList = new List<CalificationResponseDTO>();

            foreach (var cal in califications.Items)
            {
                var user = await _profileAppService.GetProfileAsync(cal.UserId);
                var newCalReponse = new CalificationResponseDTO
                {
                    Calification = cal,
                    UserName = user.UserName,
                };
                calificationsResponseList.Add(newCalReponse);
            }

            return new PagedResultDto<CalificationResponseDTO>
            {
                TotalCount = califications.TotalCount,
                Items = calificationsResponseList
            };
        }
        public async Task<DestinationDTO> GetDestinationByApiIdFromApi(int apiId)
        {
            var result = new DestinationDTO();

            var destination = await _citySearchService.SearchCityByApiId(apiId);

            var existing = await _repository.FirstOrDefaultAsync(d => d.ApiId == destination.ApiId);

            if (existing != null)
            {
                destination.Id = existing.Id;

                var calResponse = await _calificationService.GetCalificationAverageForDestination(existing.Id);

                destination.AvgCalification = calResponse.Average;
                destination.CountCalifications = calResponse.TotalCount;
            }

            return destination;
        }
        public async Task<CalificationDTO> CreateCalification(CreateUpdateCalificationDTO createUpdateCalificationDTO)
        {
            return await _calificationService.CreateAsync(createUpdateCalificationDTO);
        }
        public async Task<DestinationDTO> GetByApiIdAsync(int apiId)
        {
            var destination = await _repository.FirstOrDefaultAsync(d => d.ApiId == apiId);
            return destination != null ? ObjectMapper.Map<Destination, DestinationDTO>(destination) : throw new EntityNotFoundException(ErrorNames.DestinationNotFound);
        }
        public async Task<CalificationAverage> GetCalificationAverageForDestinationAsync(Guid destinationId)
        {
            return await _calificationService.GetCalificationAverageForDestination(destinationId);
        }
        public async Task<PagedResultDto<DestinationDTO>> GetPopularDestinationsAsync(PagedAndSortedResultRequestDto input)
        {
            var califications = await _calificationRepository.GetQueryableAsync();
            var destinations = await _repository.GetQueryableAsync();

            var destinationCalifications = califications.Join
                                                            (destinations, calification => calification.DestinationId, destination => destination.Id,
                                                            (calification, destination) => new
                                                            {
                                                                Destination = destination,
                                                                Rating = calification.Rating
                                                            });

            var query = destinationCalifications
                .GroupBy(x => new
                {
                    x.Destination.Id,
                    x.Destination.Name,
                    x.Destination.Country,
                    x.Destination.Coordinates,
                    x.Destination.Population,
                    x.Destination.Image,
                    x.Destination.ApiId
                })
                .Select(g => new DestinationDTO
                {
                    Id = g.Key.Id,
                    Name = g.Key.Name,
                    Country = g.Key.Country,
                    Latitude = g.Key.Coordinates.Latitude,
                    Longitude = g.Key.Coordinates.Longitude,
                    Population = g.Key.Population,
                    Image = g.Key.Image,
                    ApiId = g.Key.ApiId,
                    CountCalifications = g.Count(),
                    AvgCalification = (float)g.Average(x => x.Rating)
                });

            var totalCount = await AsyncExecuter.CountAsync(query);

            var items = await AsyncExecuter.ToListAsync(query.OrderByDescending(x => x.CountCalifications)
                                                             .Skip(input.SkipCount)
                                                             .Take(input.MaxResultCount));

            return new PagedResultDto<DestinationDTO>
            {
                TotalCount = totalCount,
                Items = items
            };
        }
        public async Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO)
        {
            return await _favDestinationService.CreateAsync(createFavDestinationDTO);
        }
        public async Task<FavDestinationDTO> GetDestinationFromFavList(Guid idFavDest)
        {
            return await _favDestinationService.GetAsync(idFavDest);
        } 
        public async Task<FavDestinationDTO?> GetDestinationInFavouriteList(Guid idDestination)
        {
            var fav = await _favDestinationService.GetDestinationInFavouriteList(idDestination);
            return fav.Id != Guid.Empty ? fav : null;
        }
        public async Task<PagedResultDto<FavDestinationDetailDTO>> GetFavDestinationsForUserAsync(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto)
        {
            var favListResult = await _favDestinationService.GetFavDestinationsForUser(pagedAndSortedResultRequestDto);

            var newFavList = new List<FavDestinationDetailDTO>();

            foreach (var fav in favListResult.Items)
            {
                var dest = await GetAsync(fav.Destination.Id);

                var calResponse = await _calificationService.GetCalificationAverageForDestination(dest.Id);

                fav.Destination = dest;
                fav.Destination.AvgCalification = calResponse.Average;
                fav.Destination.CountCalifications = calResponse.TotalCount;

                newFavList.Add(fav);
            }

            return new PagedResultDto<FavDestinationDetailDTO>
            {
                TotalCount = favListResult.TotalCount,
                Items = newFavList
            };
        }      
        public async Task DeleteDestinationFromFavouriteList(Guid idFavDest)
        {
            await _favDestinationService.DeleteAsync(idFavDest);
        }
    }
}
