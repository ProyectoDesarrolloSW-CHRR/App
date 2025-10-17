using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace TravelBuddy.Destinations
{
    public class GeoDbCitySearchService_IntegrationTests
    {
        private class FailingHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                throw new HttpRequestException("Simulated network error");
            }
        }

        private GeoDBCitiesSearchService CreateService()
        {
            var httpClient = new HttpClient();
            return new GeoDBCitiesSearchService(httpClient);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities()
        {
            var service = CreateService();

            var request = new SearchByNameRequestDTO { PartialCityName = "Santiag" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result.Cities);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List()
        {
            var service = CreateService();
            var request = new SearchByNameRequestDTO { PartialCityName = "daskdhaksdkasdnas" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Cities);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List_Cause_Of_Invalid_Input()
        {
            var service = CreateService();
            var request = new SearchByNameRequestDTO { PartialCityName = "" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Cities);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List_Cause_Of_Http_Client_Exception()
        {
            var httpClient = new HttpClient(new FailingHandler());
            var service = new GeoDBCitiesSearchService(httpClient);

            var request = new SearchByNameRequestDTO { PartialCityName = "Santiag" };
            var result = await service.SearchCities(request);
            
            Assert.NotNull(result);
            Assert.Empty(result.Cities);
        }
    }
}
