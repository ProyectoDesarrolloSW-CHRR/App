using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.Threading;
using TravelBuddy.Notifications;

namespace TravelBuddy.Workers;

public class WeeklySummaryWorker : AsyncPeriodicBackgroundWorkerBase
{
    public WeeklySummaryWorker(
        AbpAsyncTimer timer,
        IServiceScopeFactory serviceScopeFactory
    ) : base(timer, serviceScopeFactory)
    {
        Timer.Period = 7 * 24 * 60 * 60 * 1000;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var logger = workerContext
            .ServiceProvider
            .GetRequiredService<ILogger<WeeklySummaryWorker>>();

        using var scope = workerContext.ServiceProvider.CreateScope();

        var notificationService = scope.ServiceProvider
            .GetRequiredService<INotificationService>();

        try
        {
            await notificationService.SendWeeklySummaryNotificationsAsync();
        }
        catch (Exception ex)
        {
            logger.LogError($"Error at WeeklySummaryWorker: {ex.Message}");
        }
    }
}
