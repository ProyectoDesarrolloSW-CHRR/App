using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.TravelExperiences;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Notifications
{
    public interface INotificationService : ICrudAppService<
            NotificationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateNotificationDTO
    >
    {
        public Task<List<NotificationDTO>> GetWeeklySummaryForUserAsync();
        public Task SendWeeklySummaryNotificationsAsync();

        public Task<NotificationUserDTO> MarkNotificationAsRead(Guid notificationId);
        public Task<PagedResultDto<NotificationResponseDTO>> GetNotificationsForUserAsync(PagedAndSortedResultRequestDto pagedAndSorted);

        public Task<bool> HasUnreadNotifications();
        public Task SendNotificationsByEmailForEvents();
    }
}
