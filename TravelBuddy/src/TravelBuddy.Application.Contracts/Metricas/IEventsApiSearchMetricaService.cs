using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Metricas
{
    public interface IEventsApiSearchMetricaService : IApplicationService
    {
        Task CreateAsync(CreateEventApiSearchMetricaDTO createEventApiSearchMetricaDTO);

        Task<EventApiSearchMetricaSummaryDTO> GetMetricasSummary(PagedAndSortedResultRequestDto pagedAndSorted);
        double CalculateResponseTime(DateTime startTime);
        Task CreateMetricaRecord(SearchEventsRequestDTO searchCitiesRequestDTO, DateTime startTime, bool isSuccess);

        SearchEventsRequestDTO CreateSearchEventRecord(decimal latitude, decimal longitude);
    }
}
