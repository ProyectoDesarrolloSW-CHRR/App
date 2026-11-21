using Autofac.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using System;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using TravelBuddy.SearchCities;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Volo.Abp.Threading;
using Volo.Abp.Users;

namespace TravelBuddy;

[DependsOn(
    typeof(TravelBuddyApplicationModule),
    typeof(TravelBuddyDomainTestModule),
    typeof(AbpTestBaseModule)
)]
public class TravelBuddyApplicationTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var citySearchServiceMock = Substitute.For<ICitySearchService>();
        context.Services.AddSingleton(citySearchServiceMock);

        var calificationServiceMock = Substitute.For<ICalificationService>();
        context.Services.AddSingleton(calificationServiceMock);

        //var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        //var currentUser = Substitute.For<ICurrentUser>();
        //currentUser.IsAuthenticated.Returns(true);
        //currentUser.Id.Returns(userId);

        //context.Services.AddSingleton<ICurrentUser>(currentUser);
    }
}

