using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Hubs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace TravelBuddy.Notifications
{
    public class NotificationCreatedEventHandler : IDistributedEventHandler<NotificationCreatedEto>, ITransientDependency
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationCreatedEventHandler(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task HandleEventAsync(NotificationCreatedEto eventData)
        {
            await _hubContext.Clients.User(eventData.UserId.ToString())
                                     .SendAsync("ReceiveNotification", eventData.Notification);
        }
    }
}
