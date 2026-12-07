using Volo.Abp.Modularity;
using TravelBuddy.Destinations;
using TravelBuddy.FavoriteDestinations;
using Volo.Abp;
using Shouldly;
using Xunit;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using System;
using Volo.Abp.Users;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;
using TravelBuddy.Destinations;
using TravelBuddy.FavoriteDestinations;
using NSubstitute;

namespace TravelBuddy.Notifications;

public abstract class NotificationsAppService_Tests<TStartupModule> : TravelBuddyApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly INotificationService _notificationService;
    private readonly IDestinationAppService _destinationAppService;
    private readonly IRepository<Destination,Guid> _destinationRepository; 

    protected NotificationsAppService_Tests()
    {
        _notificationService = GetRequiredService<INotificationService>();
        _destinationAppService = GetRequiredService<IDestinationAppService>();
        _destinationRepository =  GetRequiredService<IRepository<Destination,Guid>>();
    }

    [Fact]
    public async Task Should_Create_A_Valid_Notification(){
        using (LoginAsAdmin()){
            var destination = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });
            
            var result = await _notificationService.CreateAsync(
                new CreateUpdateNotificationDTO
                {
                    Title = "Test Notification",
                    Message = "Test Content",
                    DestinationId = destination.Id
                });

            result.ShouldNotBeNull();
            result.Title.ShouldBe("Test Notification");
            result.Message.ShouldBe("Test Content");
            result.DestinationId.ShouldBe(destination.Id);
        }      
    }

    [Fact] 
    public async Task Should_Not_Create_A_Notification_If_Not_Admin(){
        using (LoginAsCommonUser()){
            var destination = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });
            
            var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
            {
                await _notificationService.CreateAsync(
                    new CreateUpdateNotificationDTO
                    {
                        Title = "Test Notification",
                        Message = "Test Content",
                        DestinationId = destination.Id
                    });
            });

            exception.ShouldNotBeNull();
        }
    }

    [Fact]
    public async Task Should_Not_Create_A_Notification_If_Not_Authenticated(){
        var destination = await _destinationAppService.CreateAsync(
            new CreateUpdateDestinationDTO
            {
                Name = "Gilbert",
                Country = "Argentina",
                Population = 963,
                Image = "https://example.com/gilbert.jpg",
                Latitude = 32.53m,
                Longitude = 58.93m
            });

        using (LoginAsNotAuthenticatedUser()){
            var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
            {
                await _notificationService.CreateAsync(
                    new CreateUpdateNotificationDTO
                    {
                        Title = "Test Notification",
                        Message = "Test Content",
                        DestinationId = destination.Id
                    });
            });

            exception.ShouldNotBeNull();
        }
    }

    [Fact]
    public async Task Should_Get_List_Of_Notifications_If_Admin(){
        using (LoginAsAdmin()){
            var destination = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });
            
            await _notificationService.CreateAsync(
                new CreateUpdateNotificationDTO
                {
                    Title = "Test Notification1",
                    Message = "Test Content",
                    DestinationId = destination.Id
                });

            await _notificationService.CreateAsync(
                new CreateUpdateNotificationDTO
                {
                    Title = "Test Notification2",
                    Message = "Test Content",
                    DestinationId = destination.Id
                });

            var result = await _notificationService.GetListAsync(new PagedAndSortedResultRequestDto());

            result.ShouldNotBeNull();
            result.TotalCount.ShouldBe(2);
        }      
    }

    [Fact]
    public async Task Should_Get_List_Of_Own_Notifications(){

        var userManager = GetRequiredService<IdentityUserManager>();  //se hace porque el create Async de notificación usa el profileAppService cuando envia notificación y si no existe el usuario en la base de datos falla el test. 
        var user = await userManager.FindByIdAsync(CommonUserId.ToString());   //Cuando se usa LoginAs... no se crea un usuario en la base de datos sino que se indica que las instrucciones a ejecutar se hagan como si fuera un usuario de cierta identidad el que las ejecuta.

        if (user == null) 
        {
            user = new IdentityUser(CommonUserId, "commonuser", "user@test.com");
            var result = await userManager.CreateAsync(user);
            
            result.Succeeded.ShouldBeTrue($"No se pudo crear el usuario de prueba: {string.Join(", ", result.Errors)}");
        }

        using (LoginAsAdmin()){
            var destination = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://example.com/gilbert.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                });
        }
        using (LoginAsCommonUser()){
            var destination = await _destinationRepository.GetAsync(d => d.Name == "Gilbert");
            var favDestDto = new CreateFavDestinationDTO
            {
                DestinationId = destination.Id,                
            };

            await _destinationAppService.AddDestinationToFavList(favDestDto);
        }
        
        using (LoginAsAdmin()){
            var destination = await _destinationRepository.GetAsync(d => d.Name == "Gilbert");
            await _notificationService.CreateAsync(
                new CreateUpdateNotificationDTO
                {
                    Title = "Test Notification",
                    Message = "Test Content",
                    DestinationId = destination.Id
                });

        }      

        using (LoginAsCommonUser()){

            var result = await _notificationService.GetNotificationsForUserAsync(new PagedAndSortedResultRequestDto());

            result.ShouldNotBeNull();
            result.Items.Count.ShouldBe(1);
        }
    }
        

}
