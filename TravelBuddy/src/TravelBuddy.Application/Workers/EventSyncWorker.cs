using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Threading;
using TravelBuddy.Destinations;
using TravelBuddy.Events;

namespace TravelBuddy.Workers;

public class EventSyncWorker : AsyncPeriodicBackgroundWorkerBase
{
    public EventSyncWorker(
        AbpAsyncTimer timer,
        IServiceScopeFactory serviceScopeFactory
    ) : base(timer, serviceScopeFactory)
    {
        Timer.Period = 24 * 60 * 60 * 1000;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var logger = workerContext
            .ServiceProvider
            .GetRequiredService<ILogger<EventSyncWorker>>();

        using var scope = workerContext.ServiceProvider.CreateScope();

        var destinationService = scope.ServiceProvider
            .GetRequiredService<IDestinationAppService>();

        try
        {
            await destinationService.SendNotificationsByEmailForEvents();
        }
        catch (Exception ex)
        {
            logger.LogError($"Error at EventSyncWorker: {ex.Message}");
        }
    }
}