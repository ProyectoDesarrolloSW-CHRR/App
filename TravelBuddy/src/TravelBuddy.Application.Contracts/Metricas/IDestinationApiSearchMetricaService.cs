using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Metricas
{
    public interface IDestinationApiSearchMetricaService : IApplicationService
    {
        Task CreateAsync(CreateDestinationApiSearchMetricaDTO createDestinationApiSearchMetricaDTO);

        Task<DestinationApiSearchMetricaSummaryDTO> GetMetricasSummary();
        double CalculateResponseTime(DateTime startTime);
        Task CreateMetricaRecord(DateTime startTime, bool isSuccess);
    }
}
