using Microsoft.Extensions.Configuration;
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
using TravelBuddy.Errors;
using TravelBuddy.Metricas.Events;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Events
{
    public class TicketMasterEventSearchService : ApplicationService, IEventSearchService
    {
        private const string BaseUrl = "https://app.ticketmaster.com/discovery/v2/events.json";
        private readonly HttpClient _httpClient;
        private readonly IEventsApiSearchMetricaService _eventsApiSearchMetricaService;
        private readonly string _apiKey;

        public TicketMasterEventSearchService(
            HttpClient httpClient,
            IEventsApiSearchMetricaService eventsApiSearchMetricaService,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _eventsApiSearchMetricaService = eventsApiSearchMetricaService;
            _apiKey = configuration["ExternalApis:TicketMaster:ApiKey"] ?? throw new InvalidOperationException(ErrorNames.TicketMasterApiKeyMissing);
        }
        public async Task<List<EventDTO>> SearchEventsAsync(SearchEventsRequestDTO searchEventsRequestDTO)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<EventDTO>();

            if (searchEventsRequestDTO.Latitude < -90 || searchEventsRequestDTO.Latitude > 90 || searchEventsRequestDTO.Longitude < -180 || searchEventsRequestDTO.Longitude > 180) return result;
            
            var lat = searchEventsRequestDTO.Latitude.ToString(CultureInfo.InvariantCulture);
            var lng = searchEventsRequestDTO.Longitude.ToString(CultureInfo.InvariantCulture);
            var urlBuilder = new StringBuilder($"{BaseUrl}?size=1&latlong={lat},{lng}&apikey={Uri.EscapeDataString(_apiKey)}");

            if (searchEventsRequestDTO.StartDate.HasValue)
            {
                urlBuilder.Append($"&startDateTime={searchEventsRequestDTO.StartDate.Value.ToUniversalTime():yyyy-MM-ddTHH:mm:ssZ}");
            }

            if (searchEventsRequestDTO.EndDate.HasValue)
            {
                urlBuilder.Append($"&endDateTime={searchEventsRequestDTO.EndDate.Value.ToUniversalTime():yyyy-MM-ddTHH:mm:ssZ}");
            }

            var url = urlBuilder.ToString();

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    await _eventsApiSearchMetricaService.CreateMetricaRecord(searchEventsRequestDTO, startTime, false);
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

                    eventDTO.name = ev.GetProperty("name").GetString() ?? string.Empty;

                    var dateTimeStr = ev
                        .GetProperty("dates")
                        .GetProperty("start")
                        .GetProperty("dateTime")
                        .GetString();

                    if (DateTime.TryParse(dateTimeStr, out var dt))
                        eventDTO.dateTime = dt;

                    result.Add(eventDTO);
                }

                await _eventsApiSearchMetricaService.CreateMetricaRecord(searchEventsRequestDTO, startTime, true);
                return result;
            } catch (Exception)
            {
                await _eventsApiSearchMetricaService.CreateMetricaRecord(searchEventsRequestDTO, startTime, false);
                return [];
            }
        }
    }
}
