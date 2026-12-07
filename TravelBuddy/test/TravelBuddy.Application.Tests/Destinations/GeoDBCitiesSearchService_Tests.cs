using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

        private class MockHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseFactory;

            public List<HttpRequestMessage> Requests { get; } = new();

            public MockHttpMessageHandler(
                Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
            {
                _responseFactory = responseFactory;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                Requests.Add(request);

                return Task.FromResult(_responseFactory(request));
            }
        }

        private GeoDBCitiesSearchService CreateMockService(HttpClient httpClient)
        {
            var metricService = Substitute.For<IDestinationApiSearchMetricaService>();

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ExternalApis:GeoDB:ApiKey"] = "FAKE_API_KEY",
                    ["Wikimedia:UserAgent"] = "TravelBuddy-Test/1.0"
                })
                .Build();

            var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var mapper = new MapperConfiguration(cfg =>
                cfg.AddProfile<TravelBuddyApplicationAutoMapperProfile>())
                .CreateMapper();

            var objectMapper = new TestObjectMapper(mapper);

            var lazyServiceProvider = Substitute.For<IAbpLazyServiceProvider>();

            lazyServiceProvider
                .LazyGetRequiredService<IObjectMapper>()
                .Returns(objectMapper);

            lazyServiceProvider
                .LazyGetService<IObjectMapper>(
                    Arg.Any<Func<IServiceProvider, object>>())
                .Returns(objectMapper);

            return new GeoDBCitiesSearchService(
                httpClient,
                metricService,
                configuration,
                memoryCache)
            {
                LazyServiceProvider = lazyServiceProvider
            };
        }

        private static HttpResponseMessage CreateMockResponse(string json)
        {
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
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

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Return_Countries_From_Mocked_Api_Response()
        {
            var handler = new MockHttpMessageHandler(_ =>
                    CreateMockResponse("""
            {
                "data": [],
                "metadata": {
                    "totalCount": 0
                }
            }
            """));

            var service = CreateMockService(new HttpClient(handler));

            var result = await service.SearchCountries("Unite");

            Assert.NotNull(result);
            Assert.Empty(result);
            Assert.Single(handler.Requests);

            handler.Requests[0].RequestUri!.ToString()
                .ShouldContain("/countries?namePrefix=Unite");
        }

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Return_Regions_From_Mocked_Api_Response()
        {
            var handler = new MockHttpMessageHandler(_ =>
                    CreateMockResponse("""
            {
                "data": [],
                "metadata": {
                    "totalCount": 0
                }
            }
            """));

            var service = CreateMockService(new HttpClient(handler));

            var result = await service.SearchRegions("AR", "Entre");

            Assert.NotNull(result);
            Assert.Empty(result);
            Assert.Single(handler.Requests);

            handler.Requests[0].RequestUri!.ToString()
                .ShouldContain("/countries/AR/regions?namePrefix=Entre");
        }

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Return_Cities_From_Mocked_Api_Response()
        {
            var handler = new MockHttpMessageHandler(_ =>
                    CreateMockResponse("""
            {
                "metadata": {
                    "totalCount": 25
                },
                "data": []
            }
            """));

            var service = CreateMockService(new HttpClient(handler));

            var request = new SearchRequestDTO
            {
                PartialCityName = "Santiag"
            };

            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Equal(25, result.TotalCount);
            Assert.Empty(result.Items);
            Assert.Single(handler.Requests);

            handler.Requests[0].RequestUri!.ToString()
                .ShouldContain("namePrefix=Santiag");
        }

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Search_Cities_When_City_Name_Is_Empty()
        {
            var handler = new MockHttpMessageHandler(_ =>
                    CreateMockResponse("""
            {
                "metadata": {
                    "totalCount": 0
                },
                "data": []
            }
            """));

            var service = CreateMockService(new HttpClient(handler));

            var request = new SearchRequestDTO
            {
                PartialCityName = ""
            };

            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Single(handler.Requests);

            handler.Requests[0].RequestUri!.ToString()
                .ShouldNotContain("namePrefix=");
        }

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Return_Empty_List_When_Mocked_Api_Returns_Error()
        {
            var handler = new MockHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.InternalServerError));

            var service = CreateMockService(new HttpClient(handler));

            var request = new SearchRequestDTO
            {
                PartialCityName = "Santiag"
            };

            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            Assert.Single(handler.Requests);
        }

        [Fact]
        [Trait("Category", "UnitTest")]
        public async Task Should_Not_Call_Api_When_MinPopulation_Is_Negative()
        {
            var handler = new MockHttpMessageHandler(_ =>
                throw new InvalidOperationException("The API should not be called."));

            var service = CreateMockService(new HttpClient(handler));

            var request = new SearchRequestDTO
            {
                MinPopulation = -100000
            };

            var result = await service.SearchCities(request);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            Assert.Empty(handler.Requests);
        }
    }
}
