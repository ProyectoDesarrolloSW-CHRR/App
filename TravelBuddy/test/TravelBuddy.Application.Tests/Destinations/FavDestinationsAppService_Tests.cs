using Shouldly;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TravelBuddy.FavoriteDestinations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Security.Claims;
using Xunit;

namespace TravelBuddy.Destinations
{
    public abstract class FavDestinationsAppService_Tests<TStartupModule>
        : TravelBuddyApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly IFavDestinationService _service;
        private readonly IRepository<FavDestination, Guid> _favRepository;
        private readonly IRepository<Destination, Guid> _destinationRepository;
        private readonly IIdentityUserRepository _userRepository;
        private readonly ICurrentPrincipalAccessor _principalAccessor;

        private Guid _userId;
        private Guid _destinationId;

        protected FavDestinationsAppService_Tests()
        {
            _service = GetRequiredService<IFavDestinationService>();
            _favRepository = GetRequiredService<IRepository<FavDestination, Guid>>();
            _destinationRepository = GetRequiredService<IRepository<Destination, Guid>>();
            _userRepository = GetRequiredService<IIdentityUserRepository>();
            _principalAccessor = GetRequiredService<ICurrentPrincipalAccessor>();
        }

        protected IDisposable Login(Guid userId)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(AbpClaimTypes.UserId, userId.ToString()) },
                "TestAuth"
            );

            return _principalAccessor.Change(new ClaimsPrincipal(identity));
        }

        private async Task SeedUserAsync()
        {
            var user = new IdentityUser(
                Guid.NewGuid(),
                "testuser",
                "test@email.com"
            );

            await _userRepository.InsertAsync(user, autoSave: true);
            _userId = user.Id;
        }

        private async Task SeedDestinationAsync()
        {
            var destination = await _destinationRepository.InsertAsync(
                new Destination
                {
                    Name = "Test Destination",
                    Country = "Country",
                    ApiId = 1,
                    Coordinates = new Coordinates(10, 10),
                    Image = "https://img.test/test.png",
                    Population = 1000
                },
                autoSave: true
            );

            _destinationId = destination.Id;
        }


        [Fact]
        public async Task Should_Create_FavDestination()
        {
            await WithUnitOfWorkAsync(async () =>
            {
                await SeedUserAsync();
                await SeedDestinationAsync();

                using (Login(_userId))
                {
                    var result = await _favRepository.InsertAsync(
                        new FavDestination
                        {
                            UserId = _userId,
                            DestinationId = _destinationId
                        },
                        autoSave: true
                    );

                    result.ShouldNotBeNull();
                    result.DestinationId.ShouldBe(_destinationId);
                }
            });
        }

        [Fact]
        public async Task Should_Throw_When_FavDestination_Already_Exists()
        {
            await WithUnitOfWorkAsync(async () =>
            {
                await SeedUserAsync();
                await SeedDestinationAsync();

                using (Login(_userId))
                {
                    await _favRepository.InsertAsync(
                        new FavDestination
                        {
                            UserId = _userId,
                            DestinationId = _destinationId
                        },
                        autoSave: true
                    );

                    var ex = await Assert.ThrowsAsync<BusinessException>(() =>
                        _service.CreateAsync(new CreateFavDestinationDTO
                        {
                            DestinationId = _destinationId
                        })
                    );

                    ex.Code.ShouldBe("TravelBuddy:DuplicateFavDestination");
                }
            });
        }

        [Fact]
        public async Task Should_Delete_FavDestination()
        {
            await WithUnitOfWorkAsync(async () =>
            {
                await SeedUserAsync();
                await SeedDestinationAsync();

                using (Login(_userId))
                {
                    var fav = await _favRepository.InsertAsync(
                        new FavDestination
                        {
                            UserId = _userId,
                            DestinationId = _destinationId
                        },
                        autoSave: true
                    );

                    await _service.DeleteAsync(fav.Id);

                    var deleted = await _favRepository.FindAsync(fav.Id);
                    deleted.ShouldBeNull();
                }
            });
        }


        [Fact]
        public async Task Should_Get_FavDestination_By_Id()
        {
            await WithUnitOfWorkAsync(async () =>
            {
                await SeedUserAsync();
                await SeedDestinationAsync();

                using (Login(_userId))
                {
                    var fav = await _favRepository.InsertAsync(
                        new FavDestination
                        {
                            UserId = _userId,
                            DestinationId = _destinationId
                        },
                        autoSave: true
                    );

                    var result = await _service.GetAsync(fav.Id);

                    result.Destination.Id.ShouldBe(_destinationId);
                }
            });
        }


        [Fact]
        public async Task Should_Get_Fav_Destinations_For_Current_User()
        {
            await WithUnitOfWorkAsync(async () =>
            {
                await SeedUserAsync();
                await SeedDestinationAsync();

                using (Login(_userId))
                {
                    await _favRepository.InsertAsync(
                        new FavDestination
                        {
                            UserId = _userId,
                            DestinationId = _destinationId
                        },
                        autoSave: true
                    );
                    
                    var result = await _favRepository.GetQueryableAsync();
                    result = result.Where(f => f.UserId == _userId);
                    result.Count().ShouldBe(1);
                }
            });
        }
    }
}