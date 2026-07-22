using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Events;
using TravelBuddy.Notifications;
using TravelBuddy.Profiles;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using IProfileAppService = TravelBuddy.Profiles.IProfileAppService;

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
        private readonly ICalificationService _calificationService;
        private readonly IProfileAppService _profileAppService;
        private readonly IRepository<Destination, Guid> _repository;
        private readonly IRepository<Calification, Guid> _calificationRepository;
        private readonly IFavDestinationService _favDestinationService;
        private readonly IEventSearchService _eventSearchService;
        private readonly INotificationService _notificationService;
        public DestinationAppService(
            IRepository<Destination, Guid> repository,
            ICitySearchService citySearchService,
            ICalificationService calificationService,
            IProfileAppService profileAppService,
            IRepository<Calification, Guid> calificationRepository,
            IFavDestinationService favDestinationService,
            IEventSearchService eventSearchService,
            INotificationService notificationService
        ) : base(repository)
        {
            _repository = repository;
            _citySearchService = citySearchService;
            _calificationService = calificationService;
            _profileAppService = profileAppService;
            _calificationRepository = calificationRepository;
            _favDestinationService = favDestinationService;
            _eventSearchService = eventSearchService;
            _notificationService = notificationService;
        }

        public override async Task<DestinationDTO> CreateAsync(CreateUpdateDestinationDTO createUpdateDestinationDTO)
        {
            try {
                var existing = await this.GetByApiIdAsync(createUpdateDestinationDTO.ApiId);
                return existing;
            } catch (Exception) {
                var dest = ObjectMapper.Map<CreateUpdateDestinationDTO, Destination>(createUpdateDestinationDTO);
                var createdDest = await _repository.InsertAsync(dest);
                return ObjectMapper.Map<Destination, DestinationDTO>(createdDest);
            }
        }
        public async Task<List<RegionResponseDTO>> searchRegionsAsync(string CountryCode, string? regionNamePrefix)
        {
            return await _citySearchService.searchRegions(CountryCode, regionNamePrefix);
        }

        public async Task<List<CountryResponseDTO>> searchCountriesAsync(string countryNamePrefix)
        {
            return await _citySearchService.searchCountries(countryNamePrefix);
        }

        public async Task<PagedResultDto<DestinationDTO>> searchCitiesAsync(SearchRequestDTO request)
        {
            var pagedResult = await _citySearchService.SearchCities(request);

            foreach (var dest in pagedResult.Items)
            {
                var existing = await Repository.FirstOrDefaultAsync(d =>
                    d.ApiId == dest.ApiId
                );
                if (existing != null)
                {
                    var avgRating = await _calificationService.GetAvgCalification(existing.Id);
                    var countCalifications = await _calificationService.GetCalificationsCount(existing.Id);

                    dest.AvgCalification = avgRating;
                    dest.countCalifications = countCalifications;
                }
            }

            return pagedResult;
        }
        public async Task<PagedResultDto<CalificationResponseDTO>> GetCalifications(CalificationsRequestDTO calificationsRequestDTO)
        {
            try {
                var result = new PagedResultDto<CalificationResponseDTO>
                {
                    TotalCount = 0,
                    Items = new List<CalificationResponseDTO>()
                };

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
            } catch (Exception) {
                return new PagedResultDto<CalificationResponseDTO> { 
                    TotalCount = 0,
                    Items = new List<CalificationResponseDTO>()
                };
            }

        }

        public async Task<PagedResultDto<CalificationResponseDTO>> GetListForUserAsync(PagedAndSortedResultRequestDto input)
        {
            try
            {
                var result = new PagedResultDto<CalificationResponseDTO>
                {
                    TotalCount = 0,
                    Items = new List<CalificationResponseDTO>()
                };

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
            catch (Exception)
            {
                return new PagedResultDto<CalificationResponseDTO>
                {
                    TotalCount = 0,
                    Items = new List<CalificationResponseDTO>()
                };
            }
        }
        public async Task<DestinationDTO> GetDestinationByApiIdFromApi(int apiId)
        {
            var result = new DestinationDTO();
            try
            {

                var destination = await _citySearchService.searchCityByApiId(apiId);

                if (destination == null) return result;

                var existing = await _repository.FirstOrDefaultAsync(d =>
                        d.ApiId == destination.ApiId
                    );
                if (existing != null)
                {
                    var avgRating = await _calificationService.GetAvgCalification(existing.Id);
                    var countCalifications = await _calificationService.GetCalificationsCount(existing.Id);

                    destination.Id = existing.Id;
                    destination.AvgCalification = avgRating;
                    destination.countCalifications = countCalifications;
                }

                return destination;
            } catch (Exception)
            {
                return result;
            }
        }

        public async Task<CalificationDTO> CreateCalification(CreateUpdateCalificationDTO createUpdateCalificationDTO)
        {
            return await _calificationService.CreateAsync(createUpdateCalificationDTO);
        }

        public async Task<DestinationDTO> GetByApiIdAsync(int apiId)
        {
            var destination = await _repository.FirstOrDefaultAsync(d => d.ApiId == apiId);
            if (destination == null)
            {
                throw new Exception("Destination not found");
            }
            return ObjectMapper.Map<Destination, DestinationDTO>(destination);
        }

        public async Task<float> GetAvgCalificationByDestinationId(Guid destinationId)
        {
            return await _calificationService.GetAvgCalification(destinationId);
        }
        
        public async Task<int> GetCalificationsCountByDestinationId(Guid destinationId)
        {
            return await _calificationService.GetCalificationsCount(destinationId);
        }

        public async Task<PagedResultDto<DestinationDTO>> GetPopularDestinationsAsync(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto)
        {
            var califications = await _calificationRepository.GetQueryableAsync();
            var destinations = await _repository.GetQueryableAsync();

            var query =
                from cal in califications
                join dest in destinations on cal.DestinationId equals dest.Id
                group cal by new
                {
                    dest.Id,
                    dest.Name,
                    dest.Country,
                    dest.Coordinates,
                    dest.Population,
                    dest.Image,
                    dest.ApiId
                }
                into g
                orderby g.Count() descending
                select new DestinationDTO
                {
                    Id = g.Key.Id,
                    Name = g.Key.Name,
                    Country = g.Key.Country,
                    Latitude = g.Key.Coordinates.Latitude,
                    Longitude = g.Key.Coordinates.Longitude,
                    Population = g.Key.Population,
                    Image = g.Key.Image,
                    ApiId = g.Key.ApiId,
                    countCalifications = g.Count(),
                    AvgCalification = (float)g.Average(c => c.Rating)
                };

            var totalCount = await AsyncExecuter.CountAsync(query);

            var items = await AsyncExecuter.ToListAsync(query
                .Skip(pagedAndSortedResultRequestDto.SkipCount)
                .Take(pagedAndSortedResultRequestDto.MaxResultCount));

            return new PagedResultDto<DestinationDTO>
            {
                Items = items,
                TotalCount = totalCount
            };
        }
   
        public async Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO)
        {
            var favDestination = await _favDestinationService.CreateAsync(createFavDestinationDTO);

            var dest = await this.GetAsync(favDestination.Destination.Id);

            return await this.MapDestinationToFavDestinationDTO(dest, favDestination);
        }

        public async Task<FavDestinationDTO> GetDestinationFromFavList(Guid idFavDest)
        {
            var favDest = await _favDestinationService.GetAsync(idFavDest);

            var dest = await this.GetAsync(favDest.Destination.Id);

            return await this.MapDestinationToFavDestinationDTO(dest, favDest);
        }
      
        public async Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid idDestination)
        {

            var favDest = await _favDestinationService.GetDestinationInFavouriteList(idDestination);

            if (favDest.Destination.Id != Guid.Empty)
            {
                var dest = await this.GetAsync(favDest.Destination.Id);
                return await this.MapDestinationToFavDestinationDTO(dest, favDest);
            }

            return favDest;
        }
        public async Task<PagedResultDto<FavDestinationDTO>> GetDestinationFavouriteList(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto)
        {
            var favListResult = await _favDestinationService.GetFavDestinationsForUser(pagedAndSortedResultRequestDto);

            var newFavList = new List<FavDestinationDTO>();

            foreach (var fav in favListResult.Items)
            {
                var dest = await this.GetAsync(fav.Destination.Id);
                newFavList.Add(await this.MapDestinationToFavDestinationDTO(dest, fav));
            }

            return new PagedResultDto<FavDestinationDTO>
            {
                TotalCount = favListResult.TotalCount,
                Items = newFavList
            };
        }
       
        public async Task DeleteDestinationFromFavouriteList(Guid idFavDest)
        {
            await _favDestinationService.DeleteAsync(idFavDest);
        }
        public async Task SendNotificationsByEmailForEvents()
        {
            var favDestinations = await _favDestinationService.GetListAsync(new PagedAndSortedResultRequestDto());

            foreach (var favDest in favDestinations.Items)
            {
                var destination = await this.GetAsync(favDest.Destination.Id);

                var events = await _eventSearchService.SearchEventsAsync(
                    destination.Latitude,
                    destination.Longitude
                );

                foreach (var ev in events ?? Enumerable.Empty<EventDTO>())
                {
                    var localDate = ev.dateTime.ToLocalTime();

                    var notificationDTO = new CreateUpdateNotificationDTO
                    {
                        Title = destination.Name,
                        Message = $"{ev.name} on {localDate:dddd, MMMM dd} at {localDate:HH:mm}",
                        DestinationId = destination.Id
                    };

                    await _notificationService.CreateAsync(notificationDTO);
                }
            }
        }
        private async Task<FavDestinationDTO> MapDestinationToFavDestinationDTO(DestinationDTO dest, FavDestinationDTO favDestination)
        {
            favDestination.Destination.Id = dest.Id;
            favDestination.Destination.Name = dest.Name;
            favDestination.Destination.ApiId = dest.ApiId;
            favDestination.Destination.Latitude = dest.Latitude;
            favDestination.Destination.Longitude = dest.Longitude;
            favDestination.Destination.Population = dest.Population;
            favDestination.Destination.CreatorId = dest.CreatorId;
            favDestination.Destination.CreationTime = dest.CreationTime;
            favDestination.Destination.LastModificationTime = dest.LastModificationTime;
            favDestination.Destination.LastModifierId = dest.LastModifierId;
            favDestination.Destination.Country = dest.Country;
            favDestination.Destination.Image = dest.Image;
            favDestination.Destination.AvgCalification = await this.GetAvgCalificationByDestinationId(dest.Id);
            favDestination.Destination.countCalifications = await this.GetCalificationsCountByDestinationId(dest.Id);

            return favDestination;
        }
    }
}
