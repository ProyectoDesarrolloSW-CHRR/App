using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Destinations
{
    public class CitySearchService : ApplicationService, ICitySearchService
    {
        private static readonly string apiKey = "1b87288382msh04081de1250362fp1acf94jsn6c66e7e31d14";
        private static readonly string baseUrl = "https://wft-geo-db.p.rapidapi.com/v1/geo";
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<SearchByNameResponseDTO> SearchCities(SearchByNameRequestDTO searchByNameRequestDTO)
        {
            _httpClient.DefaultRequestHeaders.Add("X-RapidAPI-Key", apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-RapidAPI-Host", "wft-geo-db.p.rapidapi.com");
            string url = $"{baseUrl}/cities?namePrefix={Uri.EscapeDataString(searchByNameRequestDTO.PartialCityName)}&limit=5";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var data = doc.RootElement.GetProperty("data");
                var dataArray = JsonSerializer.Deserialize<List<CityDTO>>(data.GetRawText());

                var responseDTO = new SearchByNameResponseDTO
                {
                    Cities = dataArray
                };

                return responseDTO;
            }
            else
            {
                 throw new Exception("Failed to fetch city data.");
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
