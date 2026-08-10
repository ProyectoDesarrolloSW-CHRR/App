using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Metricas
{
    public interface IDestinationApiSearchMetricaService : IApplicationService
    {
        Task CreateAsync(CreateDestinationApiSearchMetricaDTO createDestinationApiSearchMetricaDTO);

        Task<DestinationApiSearchMetricaSummaryDTO> GetMetricasSummary(PagedAndSortedResultRequestDto pagedAndSorted);
        double CalculateResponseTime(DateTime startTime);
        Task CreateMetricaRecord(SearchCitiesRequestDTO searchCitiesRequestDTO, DateTime startTime, bool isSuccess);

        SearchCitiesRequestDTO CreateSearchCityRecord(string? cityPrefix, string? countryPrefix, string? regionPrefix, int? minPopulation, int? apiId);
    }
}
