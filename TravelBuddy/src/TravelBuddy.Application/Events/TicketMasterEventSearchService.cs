using Microsoft.Extensions.Hosting;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.Metricas;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Events
{
    public class TicketMasterEventSearchService : ApplicationService, IEventSearchService
    {
        private static readonly string ApiKey = "ywckX5mJQVKYXTK6zuMIDH003kOUy9ye";
        private const string BaseUrl = "https://app.ticketmaster.com/discovery/v2/events.json?size=1";
        private readonly HttpClient _httpClient;
        private readonly IDestinationApiSearchMetricaService _destinationApiSearchMetricaService;

        public TicketMasterEventSearchService(HttpClient httpClient, IDestinationApiSearchMetricaService destinationApiSearchMetricaService)
        {
            _httpClient = httpClient;
            _destinationApiSearchMetricaService = destinationApiSearchMetricaService;
        }
        public async Task<List<EventDTO>> SearchEventsAsync(decimal latitude, decimal longitude)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<EventDTO>();

            if (latitude < -90 || latitude > 90
                || longitude < -180 || longitude > 180)
                return result;
            
            
            var lat = latitude.ToString(CultureInfo.InvariantCulture);
            var lng = longitude.ToString(CultureInfo.InvariantCulture);
            var url = $"{BaseUrl}&latlong={lat},{lng}&apikey={Uri.EscapeDataString(ApiKey)}";

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    await CreateMetricaRecord(startTime, false);
                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("_embedded", out var embedded))
                    return result;

                if (!embedded.TryGetProperty("events", out var events))
                    return result;

                foreach (var ev in events.EnumerateArray())
                {
                    var eventDTO = new EventDTO();

                    eventDTO.name = ev.GetProperty("name").GetString();

                    var dateTimeStr = ev
                        .GetProperty("dates")
                        .GetProperty("start")
                        .GetProperty("dateTime")
                        .GetString();

                    if (DateTime.TryParse(dateTimeStr, out var dt))
                        eventDTO.dateTime = dt;

                    result.Add(eventDTO);
                }

                await CreateMetricaRecord(startTime, true);
                return result;
            } catch (Exception)
            {
                await CreateMetricaRecord(startTime, false);
                return new List<EventDTO>();
            }
        }

        private double CalculateResponseTime(DateTime startTime)
        {
            return (DateTime.UtcNow - startTime).TotalMilliseconds;
        }

        private async Task CreateMetricaRecord(DateTime startTime, bool isSuccess)
        {
            var metrica = new CreateDestinationApiSearchMetricaDTO
            {
                ResponseTimeMs = CalculateResponseTime(startTime),
                IsSuccess = isSuccess
            };
            await _destinationApiSearchMetricaService.CreateAsync(metrica);
        }
    }
}
