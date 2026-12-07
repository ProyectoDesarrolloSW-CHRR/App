using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Metricas.Events
{
    public interface IEventsApiSearchMetricaService : IApplicationService
    {
        Task CreateAsync(CreateEventApiSearchMetricaDTO createEventApiSearchMetricaDTO);
        Task<EventApiSearchMetricaSummaryDTO> GetMetricasSummary(PagedAndSortedResultRequestDto pagedAndSorted);
        Task CreateMetricaRecord(SearchEventsRequestDTO searchEventsRequestDTO, DateTime startTime, bool isSuccess);
    }
}
