using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            var destinations = await _citySearchService.SearchCities(request);

            foreach (var dest in destinations)
            {
                var existing = await Repository.FirstOrDefaultAsync(d =>
                    d.ApiId == dest.ApiId
                );
                if (existing != null)
                {
                    var avgRating = await _calificationService.GetAvgCalification(existing.Id);
                    var countCalifiations = await _calificationService.GetCalificationsCount(existing.Id);

                    dest.AvgCalification = avgRating;
                    dest.countCalifications = countCalifiations;
                }
            }

            return destinations;
        }

        public async Task<List<CalificationResponseDTO>> GetCalifications(DestinationDTO destDTO)
        {
            try {
                var result = new List<CalificationResponseDTO>();

                var destination = await this.GetByApiIdAsync(destDTO.ApiId);

                var califications = await _calificationService.GetCalificationsByDestinationIdAsync(destination.Id);

                foreach (var cal in califications)
                {
                    var user = await _profileAppService.GetProfileAsync(cal.UserId);
                    var newCalReponse = new CalificationResponseDTO
                    {
                        Calification = cal,
                        UserName = user.UserName,
                    };
                    result.Add(newCalReponse);
                }

                return result;
            } catch (Exception) {
                await this.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = destDTO.Name,
                        Country = destDTO.Country,
                        Latitude = destDTO.Latitude,
                        Population = destDTO.Population,
                        Longitude = destDTO.Longitude,
                        Image = destDTO.Image,
                        ApiId = destDTO.ApiId
                    }
                );
                return new List<CalificationResponseDTO>();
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

                    destination.AvgCalification = avgRating;
                    destination.countCalifications = countCalifications;
                }

                return destination;
            } catch (Exception)
            {
                return result;
            }
        }

        public async Task<Guid> CreateCalification(DestinationDTO destDTO, int rating, string comment)
        {
            var destination = await this.GetByApiIdAsync(destDTO.ApiId);
            if (destination == null)
            {
                destination = await this.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = destDTO.Name,
                        Country = destDTO.Country,
                        Latitude = destDTO.Latitude,
                        Longitude = destDTO.Longitude,
                        Image = destDTO.Image,
                        ApiId = destDTO.ApiId
                    }
                );
            }

            var calification = await _calificationService.CreateAsync(new CreateUpdateCalificationDTO
            {
                DestinationId = destination.Id,
                Rating = rating,
                Comment = comment
            });

            return calification.Id;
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

        public async Task<List<DestinationDTO>> GetPopularDestinationsAsync(int maxResultCount = 5)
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

            return query
                .Take(maxResultCount)
                .ToList();
        }
   
        public async Task<FavDestinationDTO> AddDestinationToFavList(CreateFavDestinationDTO createFavDestinationDTO)
        {
            var favDestination = await _favDestinationService.CreateAsync(createFavDestinationDTO);

            var dest = await this.GetAsync(createFavDestinationDTO.DestinationId);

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
            favDestination.Destination.AvgCalification = await this.GetAvgCalificationByDestinationId(createFavDestinationDTO.DestinationId);
            favDestination.Destination.countCalifications = await this.GetCalificationsCountByDestinationId(createFavDestinationDTO.DestinationId);

            return favDestination;
        }
    }
}
