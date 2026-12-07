using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using TravelBuddy.Destinations;
using TravelBuddy.Events;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.Metricas.Events;
using TravelBuddy.Notifications;
using TravelBuddy.Profiles;
using Volo.Abp.Application.Dtos;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Threading;
using Xunit;

namespace TravelBuddy.Workers;

public abstract class EventSyncWorker_Tests<TStartupModule> : TravelBuddyApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IEventSearchService _eventSearchService;
    private readonly IDestinationAppService _destinationAppService;
    private readonly INotificationService _notificationService;
    private readonly IRepository<Notification, Guid> _notificationRepository;
    private readonly IdentityUserManager _userManager;

    protected EventSyncWorker_Tests()
    {
        _eventSearchService = GetRequiredService<IEventSearchService>();
        _destinationAppService = GetRequiredService<IDestinationAppService>();
        _notificationService = GetRequiredService<INotificationService>();
        _notificationRepository = GetRequiredService<IRepository<Notification, Guid>>();
        _userManager = GetRequiredService<IdentityUserManager>();
    }

    private class TestableEventSyncWorker : EventSyncWorker
    {
        public TestableEventSyncWorker(
            AbpAsyncTimer timer,
            IServiceScopeFactory serviceScopeFactory)
            : base(timer, serviceScopeFactory)
        {
        }

        public Task ExecuteDoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
        {
            return DoWorkAsync(workerContext);
        }
    }

    private TestableEventSyncWorker CreateWorker()
    {
        return new TestableEventSyncWorker(
            GetRequiredService<AbpAsyncTimer>(),
            GetRequiredService<IServiceScopeFactory>()
        );
    }

    private async Task<IdentityUser> EnsureUserAsync(
        Guid userId,
        string userName,
        string email,
        bool notificationsEnabled,
        bool weeklySummary,
        bool byScreen = true,
        bool byMail = false)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            user = new IdentityUser(userId, userName, email);
            user.SetProperty(CustomProperties.NotificationsEnabled, notificationsEnabled);
            user.SetProperty(CustomProperties.WeeklySummary, weeklySummary);
            user.SetProperty(CustomProperties.ByScreen, byScreen);
            user.SetProperty(CustomProperties.ByMail, byMail);

            var result = await _userManager.CreateAsync(user);
            result.Succeeded.ShouldBeTrue();
        }
        else
        {
            user.SetProperty(CustomProperties.NotificationsEnabled, notificationsEnabled);
            user.SetProperty(CustomProperties.WeeklySummary, weeklySummary);
            user.SetProperty(CustomProperties.ByScreen, byScreen);
            user.SetProperty(CustomProperties.ByMail, byMail);

            var result = await _userManager.UpdateAsync(user);
            result.Succeeded.ShouldBeTrue();
        }

        return user;
    }

    private async Task<DestinationDTO> CreateFavoriteDestinationForCommonUserAsync()
    {
        DestinationDTO destination;
        using (LoginAsAdmin())
        {
            destination = await _destinationAppService.CreateAsync(new CreateUpdateDestinationDTO
            {
                Name = "Buenos Aires",
                Country = "Argentina",
                Population = 3000000,
                Image = "https://example.com/ba.jpg",
                Latitude = -34.6037m,
                Longitude = -58.3816m
            });
        }

        using (LoginAsCommonUser())
        {
            await _destinationAppService.AddDestinationToFavList(new CreateFavDestinationDTO
            {
                DestinationId = destination.Id
            });
        }

        return destination;
    }

    [Fact]
    public async Task Should_Query_Events_And_Generate_Notifications_For_Eligible_Users()
    {
        await EnsureUserAsync(
            CommonUserId,
            "commonuser",
            "commonuser@test.com",
            notificationsEnabled: true,
            weeklySummary: false,
            byScreen: true,
            byMail: false
        );

        var destination = await CreateFavoriteDestinationForCommonUserAsync();

        var returnedEvents = new List<EventDTO>
        {
            new EventDTO { name = "Rock Festival", dateTime = new DateTime(2026, 12, 20, 20, 0, 0, DateTimeKind.Utc) },
            new EventDTO { name = "Jazz Night", dateTime = new DateTime(2026, 12, 22, 21, 30, 0, DateTimeKind.Utc) }
        };

        _eventSearchService.ClearReceivedCalls();
        _eventSearchService
            .SearchEventsAsync(Arg.Any<SearchEventsRequestDTO>())
            .Returns(Task.FromResult(returnedEvents));

        var worker = CreateWorker();
        await worker.ExecuteDoWorkAsync(new PeriodicBackgroundWorkerContext(ServiceProvider));

        await _eventSearchService.Received(1).SearchEventsAsync(
            Arg.Is<SearchEventsRequestDTO>(req =>
                req.Latitude == destination.Latitude &&
                req.Longitude == destination.Longitude)
        );

        var allNotifications = await _notificationRepository.GetListAsync();
        allNotifications.Count.ShouldBe(2);
        allNotifications.ShouldAllBe(n => n.DestinationId == destination.Id && n.Title == destination.Name);
        allNotifications.ShouldContain(n => n.Message.Contains("Rock Festival"));
        allNotifications.ShouldContain(n => n.Message.Contains("Jazz Night"));

        using (LoginAsCommonUser())
        {
            var userNotifications = await _notificationService.GetNotificationsForUserAsync(new PagedAndSortedResultRequestDto());
            userNotifications.TotalCount.ShouldBe(2);
            userNotifications.Items.Count.ShouldBe(2);
        }
    }

    [Fact]
    public async Task Should_Not_Query_Events_When_User_Has_Notifications_Disabled_Or_Weekly_Summary()
    {
        await EnsureUserAsync(
            CommonUserId,
            "commonuser",
            "commonuser@test.com",
            notificationsEnabled: false,
            weeklySummary: false
        );

        await CreateFavoriteDestinationForCommonUserAsync();

        _eventSearchService.ClearReceivedCalls();

        var worker = CreateWorker();
        await worker.ExecuteDoWorkAsync(new PeriodicBackgroundWorkerContext(ServiceProvider));

        await _eventSearchService.DidNotReceive().SearchEventsAsync(Arg.Any<SearchEventsRequestDTO>());

        var allNotifications = await _notificationRepository.GetListAsync();
        allNotifications.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Not_Generate_Notifications_When_No_Events_Are_Returned()
    {
        await EnsureUserAsync(
            CommonUserId,
            "commonuser",
            "commonuser@test.com",
            notificationsEnabled: true,
            weeklySummary: false
        );

        var destination = await CreateFavoriteDestinationForCommonUserAsync();

        _eventSearchService.ClearReceivedCalls();
        _eventSearchService
            .SearchEventsAsync(Arg.Any<SearchEventsRequestDTO>())
            .Returns(Task.FromResult(new List<EventDTO>()));

        var worker = CreateWorker();
        await worker.ExecuteDoWorkAsync(new PeriodicBackgroundWorkerContext(ServiceProvider));

        await _eventSearchService.Received(1).SearchEventsAsync(
            Arg.Is<SearchEventsRequestDTO>(req =>
                req.Latitude == destination.Latitude &&
                req.Longitude == destination.Longitude)
        );

        var allNotifications = await _notificationRepository.GetListAsync();
        allNotifications.ShouldBeEmpty();
    }
}
