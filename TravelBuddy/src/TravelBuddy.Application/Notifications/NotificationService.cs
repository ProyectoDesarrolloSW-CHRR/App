using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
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

namespace TravelBuddy.Notifications
{
    [Authorize(Roles = "admin")]
    public class NotificationService : CrudAppService<
            Notification,
            NotificationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateNotificationDTO>,
            INotificationService
    {

        private readonly IRepository<Notification, Guid> _repository;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<FavDestination, Guid> _favDestinationRepository;
        private readonly IEmailSender _emailSender;
        private readonly IProfileAppService _profileAppService;
        public NotificationService(
            IRepository<Notification, Guid> repository,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IRepository<FavDestination, Guid> favDestinationRepository,
            IEmailSender emailSender, 
            IProfileAppService profileAppService
        ) : base(repository)
        {
            _repository = repository;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
            _favDestinationRepository = favDestinationRepository;
            _emailSender = emailSender;
            _profileAppService = profileAppService;  
        }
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

        public async Task SendNotificationTo(Guid userId, NotificationDTO notification)
        {
            var user = await _profileAppService.GetProfileAsync(userId);

            if (user.ByMail) 
            {
                await _emailSender.SendAsync(
                    user.Email,
                    notification.Title,
                    notification.Message
                );
            }
        }
    }
}
