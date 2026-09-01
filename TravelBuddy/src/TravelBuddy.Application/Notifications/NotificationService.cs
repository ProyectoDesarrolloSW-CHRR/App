using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.Events;
using TravelBuddy.Profiles;
using TravelBuddy.TravelExperiences;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.TextTemplating;
using Volo.Abp.Users;

namespace TravelBuddy.Notifications
{
    public class NotificationService : CrudAppService<
            Notification,
            NotificationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateNotificationDTO>,
            INotificationService
    {

        private readonly IRepository<Notification, Guid> _repository;
        private readonly IRepository<NotificationUser> _notificationUserRepository;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<FavDestination, Guid> _favDestinationRepository;
        private readonly IRepository<Destination, Guid> _destinationRepository;
        private readonly IEmailSender _emailSender;
        private readonly IProfileAppService _profileAppService;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IIdentityUserRepository _userRepository;
        private readonly IEventSearchService _eventSearchService;
        private readonly IDistributedEventBus _distributedEventBus;

        public NotificationService(
            IRepository<Notification, Guid> repository,
            IRepository<NotificationUser> notificationUserRepository,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IRepository<FavDestination, Guid> favDestinationRepository,
            IRepository<Destination, Guid> destinationRepository,
            IEmailSender emailSender,
            IProfileAppService profileAppService,
            ITemplateRenderer templateRenderer,
            IIdentityUserRepository userRepository,
            IEventSearchService eventSearchService,
            IDistributedEventBus distributedEventBus
        ) : base(repository)
        {
            _repository = repository;
            _notificationUserRepository = notificationUserRepository;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
            _favDestinationRepository = favDestinationRepository;
            _destinationRepository = destinationRepository;
            _emailSender = emailSender;
            _profileAppService = profileAppService;
            _templateRenderer = templateRenderer;
            _userRepository = userRepository;
            _eventSearchService = eventSearchService;
            _distributedEventBus = distributedEventBus;
        }
        [Authorize(Roles = "admin")]
        public override async Task<NotificationDTO> CreateAsync(CreateUpdateNotificationDTO input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create notifications");
            }

            if (!_currentUser.IsInRole("admin"))
            {
                throw new AbpAuthorizationException("You do not have permission to create notifications");
            }

            var queryable = await _favDestinationRepository.GetQueryableAsync();

            var users = await AsyncExecuter.ToListAsync(
                queryable
                    .Where(fd => fd.DestinationId == input.DestinationId)
                    .Select(fd => fd.UserId)
                    .Distinct()
            );

            var notification = new Notification(
                _guidGenerator.Create(),
                input.Title,
                input.Message,
                input.DestinationId
            );

            var eligibleUsers = new List<Guid>();

            foreach (var userId in users)
            {
                var user = await _profileAppService.GetProfileAsync(userId);

                if (!user.NotificationsEnabled) continue;

                notification.AddNotificationUser(userId);
                eligibleUsers.Add(userId);
            }

            await _repository.InsertAsync(notification, autoSave: true);

            var notificationDTO = ObjectMapper.Map<Notification, NotificationDTO>(notification);

            foreach (var userId in eligibleUsers)
            {
                var user = await _profileAppService.GetProfileAsync(userId);

                if (user.ByMail)
                {
                    await SendNotificationTo(user, notificationDTO);
                }

                if (user.ByScreen)
                {
                    await PublishNotificationToScreenAsync(userId, notification);
                }
            }

            return notificationDTO;
        }

        [Authorize(Roles = "admin")]
        public override async Task<NotificationDTO> GetAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create notifications");
            }

            if (!_currentUser.IsInRole("admin"))
            {
                throw new AbpAuthorizationException("You do not have permission to create notifications");
            }

            var queryable = await _repository.WithDetailsAsync(n => n.NotificationUsers);

            var notification = await AsyncExecuter.FirstOrDefaultAsync(
                queryable.Where(n => n.Id == id)
            );

            if (notification == null)
            {
                throw new EntityNotFoundException(typeof(Notification), id);
            }

            return ObjectMapper.Map<Notification, NotificationDTO>(notification);
        }

        [Authorize(Roles = "admin")]
        public override async Task<PagedResultDto<NotificationDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create notifications");
            }
            if (!_currentUser.IsInRole("admin"))
            {
                throw new AbpAuthorizationException("You do not have permission to create notifications");
            }
            var queryable = await _repository.WithDetailsAsync(n => n.NotificationUsers);

            var notifications = await AsyncExecuter.ToListAsync(
                queryable
                    .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? nameof(Notification.CreationTime) : input.Sorting)
                    .PageBy(input)
            );

            var totalCount = await _repository.GetCountAsync();

            return new PagedResultDto<NotificationDTO>(
                totalCount,
                ObjectMapper.Map<List<Notification>, List<NotificationDTO>>(notifications)
            );
        }

        [Authorize(Roles = "admin")]
        public override async Task DeleteAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to delete notifications");
            }
            if (!_currentUser.IsInRole("admin"))
            {
                throw new AbpAuthorizationException("You do not have permission to delete notifications");
            }

            await base.DeleteAsync(id);
        }
        [Authorize(Roles = "admin")]
        public override async Task<NotificationDTO> UpdateAsync(Guid id, CreateUpdateNotificationDTO input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to update notifications");
            }
            if (!_currentUser.IsInRole("admin"))
            {
                throw new AbpAuthorizationException("You do not have permission to update notifications");
            }
            return await base.UpdateAsync(id, input);
        }

        public async Task SendWeeklySummaryNotificationsAsync()
        {
            var users = await _userRepository.GetListAsync();

            var eligibleUsers = users.Where(u =>
                                        u.GetProperty<bool>("NotificationsEnabled") &&
                                        u.GetProperty<bool>("NotificationByMail") &&
                                        u.GetProperty<bool>("WeeklySummary")
                                    ).ToList();

            if (!eligibleUsers.Any()) return;

            foreach (var user in eligibleUsers)
            {
                try
                {
                    var notifications = await GenerateWeeklySummaryNotificationsAsync(user.Id);

                    if (!notifications.Any()) continue;

                    var emailBody = await _templateRenderer.RenderAsync(
                        "NotificationList",
                        new
                        {
                            username = user.UserName ?? user.Email,
                            notifications = notifications
                        }
                    );

                    await _emailSender.SendAsync(user.Email, "Weekly Event Summary - TravelBuddy", emailBody);

                    if (user.GetProperty<bool>("NotificationByScreen"))
                    {
                        await _distributedEventBus.PublishAsync(new WeeklySummaryReadyEto
                            {
                                UserId = user.Id
                            }
                        );
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(
                        ex,
                        "Failed to send weekly summary to user {UserId}",
                        user.Id
                    );
                }
            }
        }

        [Authorize]
        public async Task<PagedResultDto<NotificationResponseDTO>> GetNotificationsForUserAsync(PagedAndSortedResultRequestDto pagedAndSorted)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to view notifications");
            }

            var queryable = await _notificationUserRepository.GetQueryableAsync();
            queryable = queryable.Where(nu => nu.UserId == _currentUser.GetId());

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = queryable
                .OrderByDescending(q => q.CreationTime)
                .Skip(pagedAndSorted.SkipCount)
                .Take(pagedAndSorted.MaxResultCount);

            var notifications = new List<NotificationResponseDTO>();

            foreach (var nu in queryable.ToList())
            {
                var notification = await _repository.GetAsync(nu.NotificationId);
                var result = ObjectMapper.Map<Notification, NotificationResponseDTO>(notification);

                result.IsRead = nu.IsRead;
                notifications.Add(result);
            }

            return new PagedResultDto<NotificationResponseDTO>
            {
                TotalCount = totalCount,
                Items = notifications
            };
        }

        [Authorize]
        public async Task<NotificationUserDTO> MarkNotificationAsRead(Guid notificationId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to mark notifications as read");
            }

            var notificationUser = await _notificationUserRepository.FirstOrDefaultAsync(
                nu => nu.UserId == _currentUser.GetId() && nu.NotificationId == notificationId
            );

            if (notificationUser == null)
            {
                throw new EntityNotFoundException("Notification not found");
            }

            notificationUser.IsRead = true;

            await _notificationUserRepository.UpdateAsync(notificationUser, autoSave: true);

            return ObjectMapper.Map<NotificationUser, NotificationUserDTO>(notificationUser);
        }

        [Authorize]
        public async Task<bool> HasUnreadNotifications()
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to check notifications");
            }

            var queryable = await _notificationUserRepository.GetQueryableAsync();
            var unread = await AsyncExecuter.AnyAsync(queryable.Where(nu => nu.UserId == _currentUser.GetId() && !nu.IsRead));

            return unread;
        }

        public async Task SendNotificationTo(PublicProfileDTO user, NotificationDTO notification)
        {
            if (!user.ByMail) return;

            try
            {
                var emailBody = await _templateRenderer.RenderAsync("Notification",
                    new
                    {
                        username = user.UserName ?? user.Email,
                        title = notification.Title,
                        message = notification.Message
                    }
                );

                await _emailSender.SendAsync(user.Email, notification.Title, emailBody);
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    ex,
                    "Failed to send notification email to user {UserId}",
                    user.Id
                );
            }
        }

        public async Task SendNotificationsForEventsAsync()
        {
            var users = await _userRepository.GetListAsync();
            var eligibleUsers = users.Where(u => u.GetProperty<bool>("NotificationsEnabled") && !u.GetProperty<bool>("WeeklySummary"))
                                     .ToList();

            if (!eligibleUsers.Any()) return;

            var eligibleUserIds = eligibleUsers.Select(u => u.Id)
                                               .ToHashSet();

            var favDestinations = await _favDestinationRepository.GetListAsync(fd => eligibleUserIds.Contains(fd.UserId));

            if (!favDestinations.Any()) return;

            var groupedFavs = favDestinations.GroupBy(fd => fd.DestinationId)
                                             .ToList();

            foreach (var group in groupedFavs)
            {
                var destinationId = group.Key;
                var interestedUserIds = group.Select(fd => fd.UserId)
                                             .Distinct()
                                             .ToList();

                var destination = await _destinationRepository.FindAsync(destinationId);

                if (destination == null || destination.Coordinates == null) continue;

                var events = await _eventSearchService.SearchEventsAsync(destination.Coordinates.Latitude,  destination.Coordinates.Longitude);

                foreach (var ev in events ?? Enumerable.Empty<EventDTO>())
                {
                    var localDate = ev.dateTime.ToLocalTime();
                    var title = destination.Name;
                    var message = $"{ev.name} on {localDate:dddd, MMMM dd} at {localDate:HH:mm}";

                    var notification = new Notification(
                        _guidGenerator.Create(),
                        title,
                        message,
                        destination.Id
                    );

                    foreach (var userId in interestedUserIds)
                    {
                        notification.AddNotificationUser(userId);
                    }

                    await _repository.InsertAsync(notification, autoSave: true);

                    var notificationDTO = ObjectMapper.Map<Notification, NotificationDTO>(notification);

                    foreach (var userId in interestedUserIds)
                    {
                        var user = await _profileAppService.GetProfileInternalAsync(userId);

                        if (user.ByMail)
                        {
                            await SendNotificationTo(user, notificationDTO);
                        }

                        if (user.ByScreen)
                        {
                            await PublishNotificationToScreenAsync(userId, notification);
                        }
                    }
                }
            }
        }
        private async Task<List<NotificationDTO>> GenerateWeeklySummaryNotificationsAsync(Guid userId)
        {
            var result = new List<NotificationDTO>();

            var favDestinations = await _favDestinationRepository.GetListAsync(fd => fd.UserId == userId);

            if (!favDestinations.Any()) return result;

            var startDateTime = DateTime.UtcNow;
            var endDateTime = DateTime.UtcNow.AddDays(7);

            foreach (var fav in favDestinations)
            {
                var destination = await _destinationRepository.FindAsync(fav.DestinationId);

                if (destination == null || destination.Coordinates == null) continue;

                var events =
                    await _eventSearchService.SearchEventsAsync(
                        destination.Coordinates.Latitude,
                        destination.Coordinates.Longitude,
                        startDateTime,
                        endDateTime
                    );

                foreach (var ev in events ?? Enumerable.Empty<EventDTO>())
                {
                    var localDate = ev.dateTime.ToLocalTime();
                    var title = destination.Name;
                    var message = $"{ev.name} on {localDate:dddd, MMMM dd} at {localDate:HH:mm}";

                    var notification = new Notification(
                        _guidGenerator.Create(),
                        title,
                        message,
                        destination.Id
                    );

                    notification.AddNotificationUser(userId);

                    await _repository.InsertAsync(notification, autoSave: true);

                    var notificationDTO = ObjectMapper.Map<Notification, NotificationDTO>(notification);

                    result.Add(notificationDTO);
                }
            }

            return result;
        }

        private async Task PublishNotificationToScreenAsync(Guid userId, Notification notification)
        {
            var notificationResponse = ObjectMapper.Map<Notification, NotificationResponseDTO>(notification);

            notificationResponse.IsRead = false;

            await _distributedEventBus.PublishAsync(
                new NotificationCreatedEto
                {
                    UserId = userId,
                    Notification = notificationResponse
                }
            );
        }
    }
}
