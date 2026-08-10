using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TravelBuddy.Metricas;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using static System.Net.WebRequestMethods;

namespace TravelBuddy.Destinations
{
    public class GeoDBCitiesSearchService : ApplicationService, ICitySearchService
    {
        private static readonly string ApiKey = "1b87288382msh04081de1250362fp1acf94jsn6c66e7e31d14";
        private const string BaseUrl = "https://wft-geo-db.p.rapidapi.com/v1/geo";
        private const string Host = "wft-geo-db.p.rapidapi.com";
        private readonly HttpClient _httpClient;
        private readonly IDestinationApiSearchMetricaService _destinationApiSearchMetricaService;
        public GeoDBCitiesSearchService(HttpClient httpClient, IDestinationApiSearchMetricaService destinationApiSearchMetricaService)
        {
            _httpClient = httpClient;
            _destinationApiSearchMetricaService = destinationApiSearchMetricaService;
        }

        public async Task<List<CountryResponseDTO>> searchCountries(string countryNamePrefix)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<CountryResponseDTO>();
            var searchCityRequest = _destinationApiSearchMetricaService.CreateSearchCityRecord(null, countryNamePrefix, null, null, null);

            if (string.IsNullOrWhiteSpace(countryNamePrefix))
                return result;

            var url = $"{BaseUrl}/countries?namePrefix={Uri.EscapeDataString(countryNamePrefix)}&limit=5";
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("X-RapidAPI-Key", ApiKey);
            httpRequest.Headers.Add("X-RapidAPI-Host", Host);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);

                if (!response.IsSuccessStatusCode) { 
                    await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest ,startTime, false);
                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var data = doc.RootElement.GetProperty("data");
                var dataArray = JsonSerializer.Deserialize<List<CountryResponseDTO>>(data.GetRawText());

                if (dataArray != null) result = dataArray;

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest ,startTime, true);
                return result;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return new List<CountryResponseDTO>();
            }
        }

        public async Task<List<RegionResponseDTO>> searchRegions(string countryCode, string? regionNamePrefix)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<RegionResponseDTO>();
            var searchCityRequest = _destinationApiSearchMetricaService.CreateSearchCityRecord(null, null, regionNamePrefix, null, null);


            if (string.IsNullOrWhiteSpace(countryCode))
                return result;

            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(regionNamePrefix))
            {
                queryParams.Add(
                    $"namePrefix={Uri.EscapeDataString(regionNamePrefix.Trim())}"
                );
            }

            queryParams.Add("limit=5");
            var url =
                $"https://wft-geo-db.p.rapidapi.com/v1/geo/countries/{countryCode}/regions" +
                $"?{string.Join("&", queryParams)}";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("X-RapidAPI-Key", ApiKey);
            httpRequest.Headers.Add("X-RapidAPI-Host", Host);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);

                if (!response.IsSuccessStatusCode)
                {
                    await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var data = doc.RootElement.GetProperty("data");
                var dataArray = JsonSerializer.Deserialize<List<RegionResponseDTO>>(data.GetRawText());

                if (dataArray != null) result = dataArray;

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, true);
                return result;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return new List<RegionResponseDTO>();
            }
        }

        public async Task<PagedResultDto<DestinationDTO>> SearchCities(SearchRequestDTO request)
        {
            var startTime = DateTime.UtcNow;
            var result = new PagedResultDto<DestinationDTO>
            {
                TotalCount = 0,
                Items = new List<DestinationDTO>()
            };
            var searchCityRequest = _destinationApiSearchMetricaService.CreateSearchCityRecord(request.PartialCityName, request.Country, request.Region, request.MinPopulation, null);

            string url;

            if (request == null) return result;

            var queryParams = new List<string>();

            var cityName = request.PartialCityName?.Trim();
            var country = request.Country?.Trim();
            var region = request.Region?.Trim();

            if (!string.IsNullOrWhiteSpace(cityName))
            {
                queryParams.Add($"namePrefix={Uri.EscapeDataString(cityName)}");
            }

            if (request.MinPopulation.HasValue && request.MinPopulation.Value >= 0)
            {
                queryParams.Add($"minPopulation={request.MinPopulation.Value}");
            }
            else
            {
                if (!request.MinPopulation.HasValue)
                {
                    queryParams.Add($"minPopulation=0");
                }
                else
                {
                    return result;
                }
            }

            queryParams.Add($"limit={request.PagingAndSorting.MaxResultCount}");
            queryParams.Add($"offset={request.PagingAndSorting.SkipCount}");
            queryParams.Add("sort=-population");

            if (!string.IsNullOrWhiteSpace(region) && !string.IsNullOrWhiteSpace(country))
            {
                url =
                    $"{BaseUrl}/countries/{country}/regions/{region}/cities" +
                    $"?{string.Join("&", queryParams)}";
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(country))
                {
                    queryParams.Insert(0, $"countryIds={Uri.EscapeDataString(country)}");
                }

                url = $"{BaseUrl}/cities?{string.Join("&", queryParams)}";
            }

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("X-RapidAPI-Key", ApiKey);
            httpRequest.Headers.Add("X-RapidAPI-Host", Host);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);

                if (!response.IsSuccessStatusCode)
                {
                    await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var totalResults = doc.RootElement.GetProperty("metadata").GetProperty("totalCount").GetInt32();
                result.TotalCount = totalResults;

                var data = doc.RootElement.GetProperty("data");
                var dataArray = JsonSerializer.Deserialize<List<CityDTO>>(data.GetRawText());

                var destList = new List<DestinationDTO>();
                
                if (dataArray != null)
                {   
                    foreach (var city in dataArray)
                    {
                        var imageUrl = await GetCityImageAsync(city.wikiDataId);
                        destList.Add(new DestinationDTO
                        {
                            Name = city.name,
                            Country = city.country,
                            Population = city.population,
                            Latitude = city.latitude,
                            Longitude = city.longitude,
                            Image = string.IsNullOrWhiteSpace(imageUrl)
                                ? TravelBuddyConsts.DefaultDestinationImage
                                : imageUrl,
                            ApiId = city.id
                        });
                    }
                }

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, true);
                return new PagedResultDto<DestinationDTO>
                {
                    TotalCount = result.TotalCount,
                    Items = destList
                };
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return new PagedResultDto<DestinationDTO>
                {
                    TotalCount = 0,
                    Items = new List<DestinationDTO>()
                };
            }
        }

        public async Task<DestinationDTO> searchCityByApiId(int apiId)
        {
            var startTime = DateTime.UtcNow;
            var result = new DestinationDTO();
            var searchCityRequest = _destinationApiSearchMetricaService.CreateSearchCityRecord(null, null, null, null, apiId);

            if (apiId <= 0)
                return result;

            var url = $"{BaseUrl}/cities/{apiId}";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("X-RapidAPI-Key", ApiKey);
            httpRequest.Headers.Add("X-RapidAPI-Host", Host);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);

                if (!response.IsSuccessStatusCode)
                {
                    await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var data = doc.RootElement.GetProperty("data");

                var city = JsonSerializer.Deserialize<CityDTO>(data.GetRawText());

                if (city != null)
                {
                    var imageUrl = await GetCityImageAsync(city.wikiDataId);
                    result = new DestinationDTO
                    {
                        Name = city.name,
                        Country = city.country,
                        Population = city.population,
                        Latitude = city.latitude,
                        Longitude = city.longitude,
                        Image = string.IsNullOrWhiteSpace(imageUrl)
                        ? TravelBuddyConsts.DefaultDestinationImage
                        : imageUrl,
                        ApiId = apiId
                    };
                }

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, true);
                return result;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return new DestinationDTO();
            }
        }

        private async Task<string> GetCityImageAsync(string wikiDataId)
        {
            if (string.IsNullOrEmpty(wikiDataId))
                return null;

            try
            {
                var wikidataUrl = $"https://www.wikidata.org/wiki/Special:EntityData/{wikiDataId}.json";

                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                    "AppleWebKit/537.36 (KHTML, like Gecko) " +
                    "Chrome/140.0.0.0 Safari/537.36");

                var response = await _httpClient.GetAsync(wikidataUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);
                var entities = doc.RootElement.GetProperty("entities");

                if (!entities.TryGetProperty(wikiDataId, out var entity))
                    return null;

                var claims = entity.GetProperty("claims");

                if (!claims.TryGetProperty("P18", out var images))
                    return null;

                foreach (var imageClaim in images.EnumerateArray())
                {
                    if (!imageClaim.TryGetProperty("mainsnak", out var mainsnak))
                        continue;
                    if (!mainsnak.TryGetProperty("datavalue", out var datavalue))
                        continue;
                    if (!datavalue.TryGetProperty("value", out var valueElement))
                        continue;

                    var value = valueElement.GetString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        return $"https://commons.wikimedia.org/wiki/Special:FilePath/{Uri.EscapeDataString(value)}";
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}