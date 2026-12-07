using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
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
    public class WeeklySummaryReadyEventHandler : IDistributedEventHandler<WeeklySummaryReadyEto>, ITransientDependency
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<WeeklySummaryReadyEventHandler> _logger;

        public WeeklySummaryReadyEventHandler(
            IHubContext<NotificationHub> hubContext,
            ILogger<WeeklySummaryReadyEventHandler> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task HandleEventAsync(WeeklySummaryReadyEto eventData)
        {
            await _hubContext.Clients.User(eventData.UserId.ToString())
                                     .SendAsync("WeeklySummaryReady", eventData);
        }
    }
}
