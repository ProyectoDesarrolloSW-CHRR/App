using Microsoft.AspNetCore.Authorization;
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
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.TextTemplating;
using Volo.Abp.Users;
using Volo.Abp.Domain.Entities;
using Volo.Abp;
using Microsoft.Extensions.Logging;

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
            IEventSearchService eventSearchService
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
            var users = queryable
                            .Where(queryable => queryable.DestinationId == input.DestinationId)
                            .Select(fd => fd.UserId)
                            .Distinct()
                            .ToList();

            var notification = new Notification(
                _guidGenerator.Create(),
                input.Title,
                input.Message,
                input.DestinationId
            );

            foreach (var userId in users)
            {
                notification.AddNotificationUser(userId);
            }

            await _repository.InsertAsync(notification, autoSave: true);

            var notificationDTO = ObjectMapper.Map<Notification, NotificationDTO>(notification);

            foreach (var userId in users)
            {
                await SendNotificationTo(userId, notificationDTO);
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

        [Authorize]
        public async Task<List<NotificationDTO>> GetWeeklySummaryForUserAsync()
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to view notifications");
            } 

            var user = await _profileAppService.GetProfileAsync(_currentUser.GetId());

            if (!user.WeeklySummary)
            {
                throw new BusinessException("TravelBuddy:WeeklySummaryDisabled")
                            .WithData("message", "Weekly summary is disabled for this user");
            }

            return await GetWeeklySummaryForUserInternalAsync(_currentUser.GetId());
        }

        private async Task<List<NotificationDTO>> GetWeeklySummaryForUserInternalAsync(Guid userId)
        {
            var result = new List<NotificationDTO>();
            var favDestinations = await _favDestinationRepository.GetListAsync(fd => fd.UserId == userId);

            if (!favDestinations.Any())
            {
                return result;
            }

            var startDateTime = DateTime.UtcNow;
            var endDateTime = DateTime.UtcNow.AddDays(7);

            foreach (var fav in favDestinations)
            {
                var destination = await _destinationRepository.FindAsync(fav.DestinationId);
                if (destination == null || destination.Coordinates == null) continue;

                var events = await _eventSearchService.SearchEventsAsync(
                    destination.Coordinates.Latitude,
                    destination.Coordinates.Longitude,
                    startDateTime,
                    endDateTime
                );

                foreach (var ev in events ?? Enumerable.Empty<EventDTO>())
                {
                    var localDate = ev.dateTime.ToLocalTime();
                    result.Add(new NotificationDTO
                    {
                        Id = Guid.NewGuid(),
                        Title = destination.Name,
                        Message = $"{ev.name} on {localDate:dddd, MMMM dd} at {localDate:HH:mm}",
                        DestinationId = destination.Id,
                        CreationTime = DateTime.UtcNow
                    });
                }
            }

            return result;
        }

        public async Task SendWeeklySummaryNotificationsAsync()
        {
            var users = await _userRepository.GetListAsync();

            foreach (var user in users)
            {
                var byMail = user.GetProperty<bool>("NotificationByMail");
                var weeklySummary = user.GetProperty<bool>("WeeklySummary");

                if (byMail && weeklySummary)
                {
                    try
                    {
                        var notifications = await GetWeeklySummaryForUserInternalAsync(user.Id);
                        if (notifications != null && notifications.Any())
                        {
                            var emailBody = await _templateRenderer.RenderAsync(
                                "NotificationList",
                                new
                                {
                                    username = user.UserName ?? user.Email,
                                    notifications = notifications,
                                }
                            );

                            await _emailSender.SendAsync(
                                user.Email,
                                "Weekly Event Summary - TravelBuddy",
                                emailBody
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Failed to send weekly summary email to user {user.Id}: {ex.Message}");
                    }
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

            var totalCount = queryable.Count();

            queryable = queryable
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

            if (notificationUser.UserId != _currentUser.GetId()) {
                throw new AbpAuthorizationException("You are not authorized to read this notification");
            }

            notificationUser.IsRead = true;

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

        [Authorize(Roles = "admin")]
        public async Task SendNotificationTo(Guid userId, NotificationDTO notification)
        {
            var user = await _profileAppService.GetProfileAsync(userId);

            if (user.ByMail && !user.WeeklySummary) 
            {
                try
                {
                    var emailBody = await _templateRenderer.RenderAsync(
                        "Notification",
                        new
                        {
                            username = user.UserName ?? user.Email,
                            title = notification.Title,
                            message = notification.Message
                        }
                    );

                    await _emailSender.SendAsync(
                        user.Email,
                        notification.Title,
                        emailBody
                    );

                } catch (Exception ex)
                {
                    Logger.LogError($"Failed to send notification email to user {userId}: {ex.Message}");
                }
            }
        }

        public async Task SendNotificationsByEmailForEvents()
        {
            var users = await _userRepository.GetListAsync();

            var eligibleUsers = users
                .Where(u => u.GetProperty<bool>("NotificationByMail") && !u.GetProperty<bool>("WeeklySummary"))
                .ToList();

            if (!eligibleUsers.Any())
            {
                return;
            }

            var eligibleUserIds = eligibleUsers.Select(u => u.Id).ToHashSet();

            var favDestinations = await _favDestinationRepository.GetListAsync(fd => eligibleUserIds.Contains(fd.UserId));
            if (!favDestinations.Any())
            {
                return;
            }

            var groupedFavs = favDestinations
                .GroupBy(fd => fd.DestinationId)
                .ToList();

            foreach (var group in groupedFavs)
            {
                var destinationId = group.Key;
                var interestedUserIds = group.Select(fd => fd.UserId).Distinct().ToList();

                var destination = await _destinationRepository.FindAsync(destinationId);
                if (destination == null || destination.Coordinates == null) continue;

                var events = await _eventSearchService.SearchEventsAsync(
                    destination.Coordinates.Latitude,
                    destination.Coordinates.Longitude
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

                    foreach (var userId in interestedUserIds)
                    {
                        notification.AddNotificationUser(userId);
                    }

                    await _repository.InsertAsync(notification, autoSave: true);
                    var notificationDTO = ObjectMapper.Map<Notification, NotificationDTO>(notification);

                    foreach (var userId in interestedUserIds)
                    {
                        await SendNotificationTo(userId, notificationDTO);
                    }
                }
            }
        }
    }
}
