using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TravelBuddy.Metricas
{
    public class DestinationApiSearchMetricaService : ApplicationService, IDestinationApiSearchMetricaService
    {
        private readonly IRepository<DestinationApiSearchMetrica> _destinationApiSearchMetricaRepository;
        public DestinationApiSearchMetricaService(IRepository<DestinationApiSearchMetrica> destinationApiSearchMetricaRepository)
        {
            _destinationApiSearchMetricaRepository = destinationApiSearchMetricaRepository;
        }

        public async Task CreateAsync(CreateDestinationApiSearchMetricaDTO createDestinationApiSearchMetricaDTO)
        {
            var metrica = ObjectMapper.Map<CreateDestinationApiSearchMetricaDTO,DestinationApiSearchMetrica>(createDestinationApiSearchMetricaDTO);

            await _destinationApiSearchMetricaRepository.InsertAsync(metrica, autoSave: true);
        }

        public async Task<DestinationApiSearchMetricaSummaryDTO> GetMetricasSummary()
        {
            var metricas = await _destinationApiSearchMetricaRepository.GetListAsync();

            var totalSearches = metricas.Count;
            var failedSearches = metricas.Count(m => !m.IsSuccess);
            var averageResponseTime = metricas.Any() ? metricas.Average(m => m.ResponseTimeMs) : 0;
        
            return new DestinationApiSearchMetricaSummaryDTO
            {
                AverageResponseTimeMs = averageResponseTime,
                TotalSearches = totalSearches,
                FailedSearches = failedSearches
            };
        }
    }
}
