using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Notifications
{
    public interface INotificationService : ICrudAppService<
        NotificationDTO,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateNotificationDTO>
    {
        Task SendWeeklySummaryNotificationsAsync();
        Task<PagedResultDto<NotificationResponseDTO>> GetNotificationsForUserAsync(PagedAndSortedResultRequestDto pagedAndSorted);
        Task<NotificationUserDTO> MarkNotificationAsRead(Guid notificationId);
        Task<bool> HasUnreadNotifications();
        Task SendNotificationsForEventsAsync();
    }
}
