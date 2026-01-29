using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly;
using Xunit;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Security.Claims;
using Volo.Abp.MultiTenancy;
using System.Security.Claims;
using TravelBuddy.Destinations;
using TravelBuddy.TravelExperiences;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Users;

namespace TravelBuddy.TravelExperiences;

public abstract class TravelExperiencesAppService_Tests<TStartupModule>
    : TravelBuddyApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly ITravelExperienceService _travelExperiencesService;
    private readonly IDestinationAppService _destinationService;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IdentityDataSeeder _identityDataSeeder;
    private readonly ICurrentPrincipalAccessor _currentPrincipalAccessor;
    private readonly ICurrentUser _currentUser;
    protected TravelExperiencesAppService_Tests()
    {
        _travelExperiencesService = GetRequiredService<ITravelExperienceService>();
        _destinationService = GetRequiredService<IDestinationAppService>();
        _userRepository = GetRequiredService<IIdentityUserRepository>();
        _identityDataSeeder = GetRequiredService<IdentityDataSeeder>();
        _currentPrincipalAccessor = GetRequiredService<ICurrentPrincipalAccessor>();
    }

    private IDisposable LoginAs(IdentityUser user)
    {
        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(AbpClaimTypes.UserId, user.Id.ToString()),
                new Claim(AbpClaimTypes.UserName, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            },
            "TestAuth"
        );

        return _currentPrincipalAccessor.Change(new ClaimsPrincipal(identity));
    }

    [Fact]
    public async Task Should_Create_A_Valid_TravelExperience()
    {
        await _identityDataSeeder.SeedAsync(
            adminEmail: "admin@abp.io",
            adminPassword: "1q2w3E*",
            tenantId: null,
            adminUserName: "admin"
        );

        var admin = await _userRepository.FindByNormalizedUserNameAsync("ADMIN");
        admin.ShouldNotBeNull();

        using (LoginAs(admin))
        {
            var destination = await _destinationService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });

            var result = await _travelExperiencesService.CreateAsync(
                new CreateUpdateTravelExperienceDTO
                {
                    DestinationId = destination.Id,
                    Comment = "Test Comment",
                    Images = new List<string>
                    {
                        "https://example.com/image.jpg"
                    }
                });

            result.ShouldNotBeNull();
            result.Comment.ShouldBe("Test Comment");
        }
    }

    [Fact]
    public async Task Should_Throw_When_TravelExperience_Has_Invalid_Input()
    {
        await _identityDataSeeder.SeedAsync(
            adminEmail: "admin@abp.io",
            adminPassword: "1q2w3E*",
            tenantId: null,
            adminUserName: "admin"
        );

        var admin = await _userRepository.FindByNormalizedUserNameAsync("ADMIN");
        admin.ShouldNotBeNull();

        using (LoginAs(admin))
        {
            var destination = await _destinationService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });

            var exception = await Assert.ThrowsAsync<BusinessException>(async () =>
            {
                await _travelExperiencesService.CreateAsync(
                    new CreateUpdateTravelExperienceDTO
                    {
                        DestinationId = destination.Id,
                        Comment = "",
                        Images = new List<string>()
                    });
            });

            exception.Code.ShouldBe("TravelBuddy:MissedInformation");
        }
    }


}
