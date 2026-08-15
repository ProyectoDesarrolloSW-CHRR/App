using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TravelBuddy.Metricas
{
    public class DestinationApiSearchMetricaService : ApplicationService, IDestinationApiSearchMetricaService
    {
        private readonly IRepository<DestinationApiSearchMetrica> _destinationApiSearchMetricaRepository;
        private readonly IRepository<SearchCityRequest> _searchCityRequestRepository;
        public DestinationApiSearchMetricaService(IRepository<DestinationApiSearchMetrica> destinationApiSearchMetricaRepository, IRepository<SearchCityRequest> searchCityRequestRepository)
        {
            _destinationApiSearchMetricaRepository = destinationApiSearchMetricaRepository;
            _searchCityRequestRepository = searchCityRequestRepository;
        }

        public async Task CreateAsync(CreateDestinationApiSearchMetricaDTO createDestinationApiSearchMetricaDTO)
        {
            var searchCityRequest = ObjectMapper.Map<SearchCitiesRequestDTO, SearchCityRequest>(createDestinationApiSearchMetricaDTO?.SearchCitiesRequest ?? new());
            var searchRequestFromDb = await _searchCityRequestRepository.InsertAsync(searchCityRequest, autoSave: true);

            var metrica = ObjectMapper.Map<CreateDestinationApiSearchMetricaDTO,DestinationApiSearchMetrica>(createDestinationApiSearchMetricaDTO ?? new());

            metrica.SearchCityRequestId = searchRequestFromDb.Id;

            await _destinationApiSearchMetricaRepository.InsertAsync(metrica, autoSave: true);
        }

        public async Task<DestinationApiSearchMetricaSummaryDTO> GetMetricasSummary(PagedAndSortedResultRequestDto pagedAndSorted)
        {
            var queryable = await _destinationApiSearchMetricaRepository.GetQueryableAsync();
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new DestinationApiSearchMetricaSummaryDTO();

            var failedSearchesCount = await AsyncExecuter.CountAsync(queryable.Where(m => !m.IsSuccess));
            var averageResponseTime = await AsyncExecuter.AverageAsync(queryable, m => m.ResponseTimeMs);

            var paged = await AsyncExecuter.ToListAsync(queryable
                                                            .Skip(pagedAndSorted.SkipCount)
                                                            .Take(pagedAndSorted.MaxResultCount));

            var items = new List<SearchCitiesMetricaResponseDTO>();

            foreach (var metrica in paged)
            {
                var searchRequest = await _searchCityRequestRepository.GetAsync(x => x.Id == metrica.SearchCityRequestId);
                var searchRequestDTO = ObjectMapper.Map<SearchCityRequest, SearchCitiesRequestDTO>(searchRequest);
                var searchResponseDTO = ObjectMapper.Map<SearchCitiesRequestDTO, SearchCitiesMetricaResponseDTO>(searchRequestDTO);

                searchResponseDTO.ResponseTimeMs = metrica.ResponseTimeMs;
                searchResponseDTO.IsSuccess = metrica.IsSuccess;
                items.Add(searchResponseDTO);
            }

            var responseList = new PagedResultDto<SearchCitiesMetricaResponseDTO>
            {
                TotalCount = totalCount,
                Items = items
            };

            return new DestinationApiSearchMetricaSummaryDTO
            { 
                SearchCitiesRequests = responseList,
                AverageResponseTimeMs = averageResponseTime,
                TotalSearches = totalCount,
                FailedSearches = failedSearchesCount
            };
        }

        public double CalculateResponseTime(DateTime startTime)
        {
            return (DateTime.UtcNow - startTime).TotalMilliseconds;
        }

        public async Task CreateMetricaRecord(SearchCitiesRequestDTO request, DateTime startTime, bool isSuccess)
        {
            var metrica = new CreateDestinationApiSearchMetricaDTO
            {
                SearchCitiesRequest = request,
                ResponseTimeMs = CalculateResponseTime(startTime),
                IsSuccess = isSuccess
            };
            await this.CreateAsync(metrica);
        }

        public SearchCitiesRequestDTO CreateSearchCityRecord(string? cityPrefix, string? countryPrefix, string? regionPrefix, int? minPopulation, int? apiId)
        {
            return new SearchCitiesRequestDTO
            {
                CityPrefix = cityPrefix,
                CountryPrefix = countryPrefix,
                RegionPrefix = regionPrefix,
                MinPopulation = minPopulation,
                ApiId = apiId
            };
        }
    }
}
