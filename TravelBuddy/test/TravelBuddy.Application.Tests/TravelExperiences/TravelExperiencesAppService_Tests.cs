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
using Volo.Abp.Application.Dtos;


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

    private IDisposable LoginAsAdmin(IdentityUser user){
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
    public async Task Should_Create_A_Valid_TravelExperience(){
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
                Images = new List<ImageUploadInput>
                {
                    new ImageUploadInput { Content = new byte[] { 1, 2, 3 }, FileName = "image.jpg", ContentType = "image/jpeg" }
                },
                KeyWords = new List<string>
                {
                    "Test"
                }
            });

        result.ShouldNotBeNull();
        result.Comment.ShouldBe("Test Comment");
        result.Images[0].ImageUrl.ShouldStartWith($"/api/travel-experience/{result.Id}/images/");
        result.DestinationId.ShouldBe(destination.Id);

        result.KeyWords[0].word.ShouldBe("Test");
    }

    [Fact]
    public async Task Should_Throw_When_TravelExperience_Has_Invalid_Input(){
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
                    Images = new List<ImageUploadInput>(),
                    KeyWords = new List<string>()
                });
        });

        exception.Code.ShouldBe("TravelBuddy:TravelExperienceMissedInformation");
    }

    [Fact]
    public async Task Should_Get_List_Of_TravelExperiences(){

        var destination1 = await _destinationService.CreateAsync(
            new CreateUpdateDestinationDTO
            {
                Name = "Gilbert",
                Country = "Argentina",
                Population = 963,
                Image = "https://example.com/gilbert.jpg",
                Latitude = 32.53m,
                Longitude = 58.93m
            });

        var destination2 = await _destinationService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Concepcion del Uruguay",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/concepcion.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });

        await _travelExperiencesService.CreateAsync(
            new CreateUpdateTravelExperienceDTO
            {
                DestinationId = destination1.Id,
                Comment = "Test Comment",
                Images = new List<ImageUploadInput>
                {
                    new ImageUploadInput { Content = new byte[] { 1, 2, 3 }, FileName = "image.jpg", ContentType = "image/jpeg" }
                },
                KeyWords = new List<string>
                {
                    "Test"
                }
            });

        await _travelExperiencesService.CreateAsync(
            new CreateUpdateTravelExperienceDTO
            {
                DestinationId = destination2.Id,
                Comment = "Test Comment",
                Images = new List<ImageUploadInput>
                {
                    new ImageUploadInput { Content = new byte[] { 1, 2, 3 }, FileName = "image.jpg", ContentType = "image/jpeg" }
                },
                KeyWords = new List<string>
                {
                    "Test"
                }
            });

        var result = await _travelExperiencesService.GetListAsync(new PagedAndSortedResultRequestDto());

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Get_TravelExperience_List_By_Destination(){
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

        var travelExperience = await _travelExperiencesService.CreateAsync(
            new CreateUpdateTravelExperienceDTO
            {
                DestinationId = destination.Id,
                Comment = "Test Comment",
                Images = new List<ImageUploadInput>
                {
                    new ImageUploadInput { Content = new byte[] { 1, 2, 3 }, FileName = "image.jpg", ContentType = "image/jpeg" }
                },
                KeyWords = new List<string>
                {
                    "Test"
                }
            });

        var result = await _travelExperiencesService.GetListAsync(new PagedAndSortedResultRequestDto());

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(1);
        result.Items[0].Id.ShouldBe(travelExperience.Id);
    }

    [Fact]
    public async Task Should_Get_TravelExperience_By_Id(){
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

        var travelExperience = await _travelExperiencesService.CreateAsync(
            new CreateUpdateTravelExperienceDTO
            {
                DestinationId = destination.Id,
                Comment = "Test Comment",
                Images = new List<ImageUploadInput>
                {
                    new ImageUploadInput { Content = new byte[] { 1, 2, 3 }, FileName = "image.jpg", ContentType = "image/jpeg" }
                }
            });

        var result = await _travelExperiencesService.GetAsync(travelExperience.Id);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(travelExperience.Id);
    }


}
