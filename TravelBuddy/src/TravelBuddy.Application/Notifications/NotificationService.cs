using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.Profiles;
using TravelBuddy.TravelExperiences;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.Users;
using Volo.Abp.Domain.Entities;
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
        private readonly IEmailSender _emailSender;
        private readonly IProfileAppService _profileAppService;
        public NotificationService(
            IRepository<Notification, Guid> repository,
            IRepository<NotificationUser> notificationUserRepository,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IRepository<FavDestination, Guid> favDestinationRepository,
            IEmailSender emailSender,
            IProfileAppService profileAppService
        ) : base(repository)
        {
            _repository = repository;
            _notificationUserRepository = notificationUserRepository;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
            _favDestinationRepository = favDestinationRepository;
            _emailSender = emailSender;
            _profileAppService = profileAppService;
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
        public async Task<PagedResultDto<NotificationDTO>> GetNotificationsForUserAsync(SearchNotificationsRequestDTO searchNotificationsRequestDTO)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to view notifications");
            }

            var queryable = await _notificationUserRepository.GetQueryableAsync();
            queryable = queryable.Where(nu => nu.UserId == searchNotificationsRequestDTO.UserId);

            var totalCount = queryable.Count();

            queryable = queryable
                            .Skip(searchNotificationsRequestDTO.PagingAndSorting.SkipCount)
                            .Take(searchNotificationsRequestDTO.PagingAndSorting.MaxResultCount);

            var notifications = new List<Notification>();

            foreach (var nu in queryable.ToList())
            {
                var notification = await _repository.GetAsync(nu.NotificationId);
                notifications.Add(notification);
            }

            return new PagedResultDto<NotificationDTO>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Notification>, List<NotificationDTO>>(notifications)
            };
        }

        [Authorize]
        public async Task<NotificationUser> MarkNotificationAsRead(Guid notificationId)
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

            return notificationUser;
        }


        [Authorize(Roles = "admin")]
        public async Task SendNotificationTo(Guid userId, NotificationDTO notification)
        {
            var user = await _profileAppService.GetProfileAsync(userId);

            if (user.ByMail) 
            {
                try
                {
                    await _emailSender.SendAsync(
                        user.Email,
                        notification.Title,
                        notification.Message
                    );

                } catch (Exception ex)
                {
                    Logger.LogError($"Failed to send notification email to user {userId}: {ex.Message}");
                }
            }
        }
    }
}
