using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.Errors;
using TravelBuddy.Metricas;
using TravelBuddy.Metricas.Cities;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using static System.Net.WebRequestMethods;

namespace TravelBuddy.SearchCities
{
    public class GeoDBCitiesSearchService : ApplicationService, ICitySearchService
    {
        private const string BaseUrl = "https://wft-geo-db.p.rapidapi.com/v1/geo";
        private const string Host = "wft-geo-db.p.rapidapi.com";
        private const string BaseWikiDataUrl = "https://www.wikidata.org/wiki/Special:EntityData";
        private const string BaseWikiMediaUrl = "https://commons.wikimedia.org/wiki/Special:FilePath";
        private readonly HttpClient _httpClient;
        private readonly IDestinationApiSearchMetricaService _destinationApiSearchMetricaService;
        private readonly string _apiKey;
        private readonly IMemoryCache _memoryCache;
        private readonly string _wikimediaUserAgent;

        public GeoDBCitiesSearchService(
            HttpClient httpClient,
            IDestinationApiSearchMetricaService destinationApiSearchMetricaService,
            IConfiguration configuration,
            IMemoryCache memoryCache)
        {
            _httpClient = httpClient;
            _destinationApiSearchMetricaService = destinationApiSearchMetricaService;
            _apiKey = configuration["ExternalApis:GeoDB:ApiKey"] ?? throw new InvalidOperationException(ErrorNames.GeoDBApiKeyMissing);
            _memoryCache = memoryCache;
            _wikimediaUserAgent = configuration["Wikimedia:UserAgent"] ?? throw new InvalidOperationException(ErrorNames.WikimediaUserAgentHeadersMissing);
        }

        public async Task<List<CountryResponseDTO>> SearchCountries(string countryNamePrefix)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<CountryResponseDTO>();
            var searchCityRequest = new SearchCitiesRequestDTO
            {
                CountryPrefix = countryNamePrefix,
            };

            if (string.IsNullOrWhiteSpace(countryNamePrefix)) return result;

            var url = $"{BaseUrl}/countries?namePrefix={Uri.EscapeDataString(countryNamePrefix)}&limit=5";
            var httpRequest = BuildHttpMessage(url);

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
                var dataArray = JsonSerializer.Deserialize<List<JsonElement>>(data.GetRawText());

                if (dataArray == null) return result; 
                
                var countryList = ObjectMapper.Map<List<JsonElement>, List<CountryResponseDTO>>(dataArray);

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest ,startTime, true);
                return countryList;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return [];
            }
        }
        public async Task<List<RegionResponseDTO>> SearchRegions(string countryCode, string? regionNamePrefix)
        {
            var startTime = DateTime.UtcNow;
            var result = new List<RegionResponseDTO>();
            var searchCityRequest = new SearchCitiesRequestDTO { 
                CountryPrefix = countryCode,
                RegionPrefix = regionNamePrefix
            };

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
                $"{BaseUrl}/countries/{countryCode}/regions" +
                $"?{string.Join("&", queryParams)}";

            var httpRequest = BuildHttpMessage(url);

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
                var dataArray = JsonSerializer.Deserialize<List<JsonElement>>(data.GetRawText());

                if (dataArray == null) return result; 
                
                var regionList = ObjectMapper.Map<List<JsonElement>, List<RegionResponseDTO>>(dataArray);

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, true);
                return regionList;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                return [];
            }
        }
        public async Task<PagedResultDto<DestinationDTO>> SearchCities(SearchRequestDTO request)
        {
            var startTime = DateTime.UtcNow;
            var result = new PagedResultDto<DestinationDTO>();

            var searchCityRequest = new SearchCitiesRequestDTO
            {
                CountryPrefix = request.Country,
                RegionPrefix = request.Region,
                CityPrefix = request.PartialCityName,
                MinPopulation = request.MinPopulation
            };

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

            var httpRequest = BuildHttpMessage(url);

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
                var dataArray = JsonSerializer.Deserialize<List<JsonElement>>(data.GetRawText());
                
                if (dataArray == null) return result;
                
                var cityList = ObjectMapper.Map<List<JsonElement>, List<CityDTO>>(dataArray);
                var destList = new List<DestinationDTO>();
                
                foreach (var city in cityList)
                {
                    var imageUrl = await GetCityImageAsync(city.WikiDataId);
                    var destination = ObjectMapper.Map<CityDTO, DestinationDTO>(city);
                    destination.Image = string.IsNullOrWhiteSpace(imageUrl)
                                            ? TravelBuddyConsts.DefaultDestinationImage
                                            : imageUrl;

                    destList.Add(destination);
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
                return new PagedResultDto<DestinationDTO>();
            }
        }
        public async Task<DestinationDTO> SearchCityByApiId(int apiId)
        {
            var startTime = DateTime.UtcNow;
            var result = new DestinationDTO();
            var searchCityRequest = new SearchCitiesRequestDTO
            {
                ApiId = apiId
            };

            if (apiId <= 0) throw new EntityNotFoundException(ErrorNames.CityNotFound);

            var url = $"{BaseUrl}/cities/{apiId}";

            var httpRequest = BuildHttpMessage(url);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);
                
                if (!response.IsSuccessStatusCode)
                {
                    await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                    await ReadApiError(response);
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var data = doc.RootElement.GetProperty("data");
                var city = ObjectMapper.Map<JsonElement, CityDTO>(data);

                if (city == null) throw new EntityNotFoundException(ErrorNames.CityNotFound);
               
                var imageUrl = await GetCityImageAsync(city.WikiDataId);
                var destination = ObjectMapper.Map<CityDTO, DestinationDTO>(city);
                destination.Image = string.IsNullOrWhiteSpace(imageUrl)
                                        ? TravelBuddyConsts.DefaultDestinationImage
                                        : imageUrl;

                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, true);
                return destination;
            }
            catch (Exception)
            {
                await _destinationApiSearchMetricaService.CreateMetricaRecord(searchCityRequest, startTime, false);
                throw;
            }
        }
        private async Task<string> GetCityImageAsync(string wikiDataId)
        {
            if (string.IsNullOrEmpty(wikiDataId)) return string.Empty;

            var cacheKey = $"wikidata-image-{wikiDataId}";

            if (_memoryCache.TryGetValue(cacheKey, out string? cachedImage))
                return cachedImage ?? string.Empty;

            try
            {
                var wikidataUrl = $"{BaseWikiDataUrl}/{wikiDataId}.json";

                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(_wikimediaUserAgent);

                var response = await _httpClient.GetAsync(wikidataUrl);

                if ((int)response.StatusCode == 429)
                {
                    var retryTime = response.Headers.RetryAfter?.Delta
                        ?? TimeSpan.FromMinutes(5);

                    if (retryTime <= TimeSpan.Zero)
                        retryTime = TimeSpan.FromMinutes(5);

                    _memoryCache.Set(cacheKey, string.Empty, retryTime);

                    return string.Empty;
                }

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);
                var entities = doc.RootElement.GetProperty("entities");

                if (!entities.TryGetProperty(wikiDataId, out var entity))
                    return string.Empty;

                var claims = entity.GetProperty("claims");

                if (!claims.TryGetProperty("P18", out var images))
                    return string.Empty;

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
                        var imageUrl = $"{BaseWikiMediaUrl}/{Uri.EscapeDataString(value)}";

                        _memoryCache.Set(
                            cacheKey,
                            imageUrl,
                            TimeSpan.FromDays(30)
                        );

                        return imageUrl;
                    }
                }

                _memoryCache.Set(
                    cacheKey,
                    string.Empty,
                    TimeSpan.FromDays(7)
                );

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
        private HttpRequestMessage BuildHttpMessage(string url)
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("X-RapidAPI-Key", _apiKey);
            httpRequest.Headers.Add("X-RapidAPI-Host", Host);
            return httpRequest;
        }
        private async Task ReadApiError(HttpResponseMessage response)
        {
            var res = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(res);

            var data = doc.RootElement.GetProperty("errors");

            if (data[0].GetProperty("code").GetString() == ErrorNames.CityNotFoundApiCode)
            {
                throw new EntityNotFoundException(ErrorNames.CityNotFound);
            }

            if (data[0].GetProperty("message").GetString() == ErrorNames.ApiCitiesRateLimit)
            {
                throw new AbpAuthorizationException(ErrorNames.CitiesRateLimit);
            }

            throw new Exception(ErrorNames.ApiError);
        }
    }
}