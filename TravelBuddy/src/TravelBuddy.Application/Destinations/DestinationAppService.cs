using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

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
        public DestinationAppService(IRepository<Destination,Guid> repository, ICitySearchService citySearchService, ICalificationService calificationService)
            : base(repository)
        {
            _citySearchService = citySearchService;
            _calificationService = calificationService;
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

        public async Task<List<CalificationDTO>> GetCalifications(DestinationDTO destDTO)
        {
            try {
                var destination = await this.GetByApiIdAsync(destDTO.ApiId);

                return await _calificationService.GetCalificationsByDestinationIdAsync(destination.Id);
            } catch (Exception) {
                await this.CreateAsync(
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
                return new List<CalificationDTO>();
            }

        }

        public async Task<DestinationDTO> GetDestinationByApiIdFromApi(int apiId)
        {
            var result = new DestinationDTO();
            try
            {

                var destination = await _citySearchService.searchCityByApiId(apiId);

                if (destination == null) return result;

                var existing = await Repository.FirstOrDefaultAsync(d =>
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
            var destination = await Repository.FirstOrDefaultAsync(d => d.ApiId == apiId);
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
    }
}
