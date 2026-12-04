using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using TravelBuddy.Events;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.Notifications;
using TravelBuddy.Profiles;
using TravelBuddy.SearchCities;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using Volo.Abp.Validation;
using Xunit;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TravelBuddy.Destinations
{
    public abstract class DestinationsAppService_Tests<TStartupModule> : TravelBuddyApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly IDestinationAppService _destinationAppService;
        private readonly ICitySearchService _citySearchService;
        private readonly ICalificationService _calificationService;
        private readonly IProfileAppService _profileAppService;
        private readonly IRepository<Destination, Guid> _repository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<Calification, Guid> _calificationRepository;
        private readonly IFavDestinationService _favDestinationService;
        private readonly IRepository<FavDestination, Guid> _favDestinationRepository;
        private readonly IEventSearchService _eventSearchService;
        private readonly INotificationService _notificationService;
        private readonly ICurrentUser _currentUser;

        protected DestinationsAppService_Tests()
        {
            _unitOfWorkManager = GetRequiredService<IUnitOfWorkManager>();
            _repository = Substitute.For<IRepository<Destination, Guid>>();
            _citySearchService = Substitute.For<ICitySearchService>();
            _calificationRepository = Substitute.For<IRepository<Calification, Guid>>();
            _currentUser = Substitute.For<ICurrentUser>();
            _currentUser.IsAuthenticated.Returns(true);
            _calificationService = new CalificationService(_calificationRepository, _currentUser);
            _favDestinationRepository = Substitute.For<IRepository<FavDestination, Guid>>();
            _favDestinationService = new FavDestinationService(_favDestinationRepository, _currentUser);
            _profileAppService = Substitute.For<IProfileAppService>();
            _destinationAppService = GetRequiredService<IDestinationAppService>();
            _eventSearchService = GetRequiredService<IEventSearchService>();
            _notificationService = GetRequiredService<INotificationService>();
        }


        [Fact]
        public async Task Should_Return_List_Of_CityDTO_Mock()
        {
            var request = new SearchRequestDTO
            {
                PartialCityName = "Paris"
            };

            var response = new List<DestinationDTO>
            {

                new DestinationDTO
                {
                    Name = "Paris",
                    Country = "France",
                    Latitude = 48.8566m,
                    Longitude = 2.3522m,
                    Population = 2140526,
                    Image = "https://upload.wikimedia.org/wikipedia/commons/e/e6/Paris_Night.jpg"
                },
                new DestinationDTO
                {
                    Name = "Paris",
                    Country = "United States",
                    Latitude = 33.6609m,
                    Longitude = -95.5555m,
                    Population = 25171,
                    Image = "https://upload.wikimedia.org/wikipedia/commons/4/4e/Paris_Texas_Courthouse.jpg"
                }
            };

            var pagedResponse = new Volo.Abp.Application.Dtos.PagedResultDto<DestinationDTO>(response.Count, response);

            _citySearchService.SearchCities(request).Returns(pagedResponse);

            var service = new DestinationAppService(
                _repository,
                _citySearchService,
                _calificationService,
                _profileAppService,
                _calificationRepository,
                _favDestinationService
            )
            {
                LazyServiceProvider = GetRequiredService<Volo.Abp.DependencyInjection.IAbpLazyServiceProvider>()
            };

            var result = await service.SearchCitiesAsync(request);

            Assert.Equal(pagedResponse, result);

            await _citySearchService.Received(1).SearchCities(request);
        }

        [Fact]
        public async Task Should_Get_An_Empty_List_Mock()
        {
            var request = new SearchRequestDTO
            {
                PartialCityName = "asldkfjalskdfj"
            };

            var response = new Volo.Abp.Application.Dtos.PagedResultDto<DestinationDTO>(0, new List<DestinationDTO>());

            _citySearchService.SearchCities(request).Returns(response);

            var service = new DestinationAppService(
                _repository,
                _citySearchService,
                _calificationService,
                _profileAppService,
                _calificationRepository,
                _favDestinationService
            )
            {
                LazyServiceProvider = GetRequiredService<Volo.Abp.DependencyInjection.IAbpLazyServiceProvider>()
            };

            var result = await service.SearchCitiesAsync(request);

            Assert.Empty(result.Items);

            await _citySearchService.Received(1).SearchCities(request);
        }

        [Fact]
        public async Task Should_Get_An_Api_Calling_Exception_Mock()
        {
            var request = new SearchRequestDTO
            {
                PartialCityName = "Paris"
            };

            _citySearchService
                .When(x => x.SearchCities(request))
                .Do(call => { throw new Exception("Failed to fetch city data."); });

            var service = new DestinationAppService(
                _repository,
                _citySearchService,
                _calificationService,
                _profileAppService,
                _calificationRepository,
                _favDestinationService
            )
            {
                LazyServiceProvider = GetRequiredService<Volo.Abp.DependencyInjection.IAbpLazyServiceProvider>()
            };

            await Assert.ThrowsAsync<Exception>(async () => await service.SearchCitiesAsync(request));

            await _citySearchService.Received(1).SearchCities(request);
        }

        [Fact]
        public async Task Should_Get_Empty_List_Cause_Of_Invalid_Input_Mock()
        {
            var request = new SearchRequestDTO
            {
                PartialCityName = ""
            };

            var response = new Volo.Abp.Application.Dtos.PagedResultDto<DestinationDTO>(0, new List<DestinationDTO>());

            _citySearchService.SearchCities(request).Returns(response);

            var service = new DestinationAppService(
                _repository,
                _citySearchService,
                _calificationService,
                _profileAppService,
                _calificationRepository,
                _favDestinationService
            )
            {
                LazyServiceProvider = GetRequiredService<Volo.Abp.DependencyInjection.IAbpLazyServiceProvider>()
            };

            var result = await service.SearchCitiesAsync(request);

            Assert.Empty(result.Items);

            await _citySearchService.Received(1).SearchCities(request);
        }

        [Fact]
        public async Task Should_Return_A_List_Of_Most_Popular_Destinations_Mock()
        {
            var destination = new Destination
            {
                Name = "Gilbert",
                Country = "Argentina",
                Population = 963,
                Image = "image.jpg",
                Coordinates = new Coordinates(32.53m, 58.93m),
                ApiId = 1408
            };

            var calification = new Calification
            {
                DestinationId = destination.Id,
                Rating = 5,
                Comment = "Test"
            };

            _calificationRepository.GetQueryableAsync()
                .Returns(Task.FromResult(
                    new List<Calification> { calification }.AsQueryable()
                ));

            _repository.GetQueryableAsync()
                .Returns(Task.FromResult(
                    new List<Destination> { destination }.AsQueryable()
                ));

            var service = new DestinationAppService(
                _repository,
                _citySearchService,
                _calificationService,
                _profileAppService,
                _calificationRepository,
                _favDestinationService
            )
            {
                LazyServiceProvider = GetRequiredService<Volo.Abp.DependencyInjection.IAbpLazyServiceProvider>()
            };

            var result = await service.GetPopularDestinationsAsync(new Volo.Abp.Application.Dtos.PagedAndSortedResultRequestDto { MaxResultCount = 5 });

            result.ShouldNotBeNull();
            result.Items.Count.ShouldBe(1);

            var dto = result.Items[0];
            dto.Id.ShouldBe(destination.Id);
            dto.Name.ShouldBe(destination.Name);
            dto.CountCalifications.ShouldBe(1);
            dto.AvgCalification.ShouldBe(5);
        }
        
        [Fact]
        public async Task Should_Create_A_Valid_Destination()
        {
            var result = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                }
            );

            result.Id.ShouldNotBe(Guid.Empty);
            result.Name.ShouldBe("Gilbert");
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_Without_Name()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "",
                        Country = "Argentina",
                        Population = 963,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 32.53m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Name"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_Latitude_Out_Of_Range()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = 963,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Latitude"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_Population_Less_Than_Zero()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = -2,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Population"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_An_Invalid_Url()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = 100000,
                        Image = "Image",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Image"));
        }
    }
}
