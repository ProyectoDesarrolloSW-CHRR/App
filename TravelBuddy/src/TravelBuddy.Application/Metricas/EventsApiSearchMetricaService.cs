using AutoMapper.Internal.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace TravelBuddy.Metricas
{
    public class EventsApiSearchMetricaService : ApplicationService, IEventsApiSearchMetricaService
    {
        private readonly IRepository<EventsApiSearchMetrica> _eventApiSearchMetricaRepository;
        private readonly IRepository<SearchEventRequest> _searchEventRequestRepository;
        public EventsApiSearchMetricaService(IRepository<EventsApiSearchMetrica> eventApiSearchMetricaRepository, IRepository<SearchEventRequest> searchEventRequestRepository)
        {
            _eventApiSearchMetricaRepository = eventApiSearchMetricaRepository;
            _searchEventRequestRepository = searchEventRequestRepository;
        }

        public async Task CreateAsync(CreateEventApiSearchMetricaDTO createEventApiSearchMetricaDTO)
        {
            var searchEventRequest = ObjectMapper.Map<SearchEventsRequestDTO, SearchEventRequest>(createEventApiSearchMetricaDTO?.SearchEventsRequest ?? new());
            var searchEventFromDb = await _searchEventRequestRepository.InsertAsync(searchEventRequest, autoSave: true);

            var metrica = ObjectMapper.Map<CreateEventApiSearchMetricaDTO, EventsApiSearchMetrica>(createEventApiSearchMetricaDTO ?? new());

            metrica.SearchEventRequestId = searchEventFromDb.Id;

            await _eventApiSearchMetricaRepository.InsertAsync(metrica, autoSave: true);
        }

        public async Task<EventApiSearchMetricaSummaryDTO> GetMetricasSummary(PagedAndSortedResultRequestDto pagedAndSorted)
        {
            var queryable = await _eventApiSearchMetricaRepository.GetQueryableAsync();
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new EventApiSearchMetricaSummaryDTO();

            var failedSearchesCount = await AsyncExecuter.CountAsync(queryable.Where(m => !m.IsSuccess));
            var averageResponseTime = await AsyncExecuter.AverageAsync(queryable, m => m.ResponseTimeMs);

            var paged = await AsyncExecuter.ToListAsync(queryable
                                                            .Skip(pagedAndSorted.SkipCount)
                                                            .Take(pagedAndSorted.MaxResultCount));

            var items = new List<SearchEventsMetricaResponseDTO>();

            foreach (var metrica in paged)
            {
                var searchRequest = await _searchEventRequestRepository.GetAsync(x => x.Id == metrica.SearchEventRequestId);
                var searchRequestDTO = ObjectMapper.Map<SearchEventRequest, SearchEventsRequestDTO>(searchRequest);
                var searchResponseDTO = ObjectMapper.Map<SearchEventsRequestDTO, SearchEventsMetricaResponseDTO>(searchRequestDTO);

                searchResponseDTO.ResponseTimeMs = metrica.ResponseTimeMs;
                searchResponseDTO.IsSuccess = metrica.IsSuccess;
                items.Add(searchResponseDTO);
            }

            var responseList = new PagedResultDto<SearchEventsMetricaResponseDTO>
            {
                TotalCount = totalCount,
                Items = items
            };

            return new EventApiSearchMetricaSummaryDTO
            {
                SearchEventsRequests = responseList,
                AverageResponseTimeMs = averageResponseTime,
                TotalSearches = totalCount,
                FailedSearches = failedSearchesCount
            };
        }

        public double CalculateResponseTime(DateTime startTime)
        {
            return (DateTime.UtcNow - startTime).TotalMilliseconds;
        }

        public async Task CreateMetricaRecord(SearchEventsRequestDTO request, DateTime startTime, bool isSuccess)
        {
            var metrica = new CreateEventApiSearchMetricaDTO
            {
                SearchEventsRequest = request,
                ResponseTimeMs = CalculateResponseTime(startTime),
                IsSuccess = isSuccess
            };
            await this.CreateAsync(metrica);
        }

        public SearchEventsRequestDTO CreateSearchEventRecord(decimal latitude, decimal longitude)
        {
            return new SearchEventsRequestDTO
            {
                Latitude = latitude,
                Longitude = longitude
            };
        }
    }
}
