using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TravelBuddy.Metricas.Cities;
using TravelBuddy.SearchCities;
using Volo.Abp.DependencyInjection;
using Volo.Abp.ObjectMapping;
using Xunit;

namespace TravelBuddy.Destinations
{
    [Collection("GeoDB Integration Tests")]
    public class GeoDbCitySearchService_IntegrationTests
    {
        private class FailingHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                throw new HttpRequestException("Simulated network error");
            }
        }

        private sealed class TestObjectMapper : IObjectMapper
        {
            private readonly IMapper _mapper;

            public TestObjectMapper(IMapper mapper)
            {
                _mapper = mapper;
            }

            public IAutoObjectMappingProvider AutoObjectMappingProvider => throw new NotImplementedException();

            public TDestination Map<TSource, TDestination>(TSource source)
            {
                return _mapper.Map<TSource, TDestination>(source);
            }

            public TDestination Map<TSource, TDestination>(TSource source, TDestination destination)
            {
                return _mapper.Map(source, destination);
            }
        }

        private GeoDBCitiesSearchService CreateService(HttpClient? httpClient = null)
        {
            if (httpClient == null)
            {
                System.Threading.Thread.Sleep(1000);
                httpClient = new HttpClient();
            }
            var metricService = Substitute.For<IDestinationApiSearchMetricaService>();
            var configuration = BuildConfiguration();
            var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<TravelBuddyApplicationAutoMapperProfile>()).CreateMapper();
            var objectMapper = new TestObjectMapper(mapper);
            var lazyServiceProvider = Substitute.For<IAbpLazyServiceProvider>();
            lazyServiceProvider.LazyGetRequiredService<IObjectMapper>().Returns(objectMapper);
            lazyServiceProvider.LazyGetService<IObjectMapper>(Arg.Any<Func<IServiceProvider, object>>()).Returns(objectMapper);

            return new GeoDBCitiesSearchService(httpClient, metricService, configuration, memoryCache)
            {
                LazyServiceProvider = lazyServiceProvider
            };
        }

        private static IConfiguration BuildConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.secrets.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Countries_By_Name()
        {
            var service = CreateService();
            var request = "Unite";
            var result = await service.SearchCountries(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List_Of_Countries_Cause_Of_Invalid_Input()
        {
            var service = CreateService();
            var request = "";
            var result = await service.SearchCountries(request);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Regions_By_Name()
        {
            var service = CreateService();
            var country = "US";
            var region = "Calif";
            var result = await service.SearchRegions(country, region);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Regions_By_CountryCode()
        {
            var service = CreateService();
            var country = "US";
            var region = "";
            var result = await service.SearchRegions(country, region);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List_Of_Regions_Cause_Of_Invalid_Input()
        {
            var service = CreateService();
            var country = "";
            var region = "";
            var result = await service.SearchRegions(country, region);
            
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities_When_All_Optional_Fields_Are_Null()
        {
            var service = CreateService();

            var request = new SearchRequestDTO();
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities_By_Name()
        {
            var service = CreateService();

            var request = new SearchRequestDTO { PartialCityName = "Santiag" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities_By_Country()
        {
            var service = CreateService();

            var request = new SearchRequestDTO { Country = "AR" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities_By_Region()
        {
            var service = CreateService();

            var request = new SearchRequestDTO { Country = "AR", PartialCityName = "E" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_A_List_Of_Cities_By_Population()
        {
            var service = CreateService();

            var request = new SearchRequestDTO { MinPopulation = 100000 };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.NotEmpty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Not_Return_A_List_Of_Cities_When_MinPopulation_Is_Negative()
        {
            var service = CreateService();

            var request = new SearchRequestDTO { MinPopulation = -100000 };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List()
        {
            var service = CreateService();
            var request = new SearchRequestDTO { PartialCityName = "daskdhaksdkasdnas" };
            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
        }

        [Fact]
        [Trait("Category", "IntegrationTest")]
        public async Task Should_Return_An_Empty_List_Cause_Of_Http_Client_Exception()
        {
            var httpClient = new HttpClient(new FailingHandler());
            var service = CreateService(httpClient);

            var request = new SearchRequestDTO { PartialCityName = "Santiag" };
            var result = await service.SearchCities(request);
            
            Assert.NotNull(result);
            Assert.Empty(result.Items);
        }
    }
}
