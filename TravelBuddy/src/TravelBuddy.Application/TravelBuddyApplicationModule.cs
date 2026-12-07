using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TravelBuddy.Events;
using TravelBuddy.SearchCities;
using TravelBuddy.Workers;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;

namespace TravelBuddy;

[DependsOn(
    typeof(TravelBuddyDomainModule),
    typeof(TravelBuddyApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpAccountApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule)
    )]
public class TravelBuddyApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<TravelBuddyApplicationModule>();
        });
        context.Services.AddTransient<ICitySearchService, GeoDBCitiesSearchService>();

        context.Services.AddTransient<IEventSearchService, TicketMasterEventSearchService>();
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await base.OnApplicationInitializationAsync(context);
        var workerManager = context.ServiceProvider.GetRequiredService<IBackgroundWorkerManager>();
        await workerManager.AddAsync(context.ServiceProvider.GetRequiredService<EventSyncWorker>());
        await workerManager.AddAsync(context.ServiceProvider.GetRequiredService<WeeklySummaryWorker>());
    }
}
