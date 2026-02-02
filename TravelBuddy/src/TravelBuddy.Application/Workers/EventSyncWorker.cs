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

        var favRepository = scope.ServiceProvider
            .GetRequiredService<IRepository<FavDestination, Guid>>();

        var destinationRepository = scope.ServiceProvider
            .GetRequiredService<IRepository<Destination, Guid>>();

        var eventService = scope.ServiceProvider.GetRequiredService<IEventSearchService>();

        try
        {
            var favs = await favRepository.GetListAsync();

            var destinationIds = favs
                .Select(f => f.DestinationId)
                .Distinct()
                .ToList();

            if (!destinationIds.Any())
            {
                logger.LogInformation("No hay destinos favoritos.");
                return;
            }

            var destinations = await destinationRepository.GetListAsync(
                d => destinationIds.Contains(d.Id)
            );

            foreach (var dest in destinations)
            {
                try
                {
                    logger.LogInformation(
                        $"Consultando eventos para {dest.Name} ({dest.Coordinates.Latitude}, {dest.Coordinates.Longitude})"
                    );

                    var events = await eventService.SearchEventsAsync(
                        dest.Coordinates.Latitude,
                        dest.Coordinates.Longitude
                    );

                    logger.LogInformation(
                        $"Se encontraron {events.Count} eventos para {dest.Name}"
                    );

                }
                catch (Exception ex)
                {
                    logger.LogError(
                        $"Error al consultar eventos para {dest.Name}: {ex.Message}"
                    );
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError($"Error general en EventSyncWorker: {ex.Message}");
        }
    }
}