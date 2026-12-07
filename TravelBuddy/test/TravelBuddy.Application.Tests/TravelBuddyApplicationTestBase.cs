using Volo.Abp.Modularity;
using System;
using Volo.Abp.Users;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Security.Claims;
using System.Security.Claims;

namespace TravelBuddy;

public abstract class TravelBuddyApplicationTestBase<TStartupModule> : TravelBuddyTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    protected readonly Guid AdminId = Guid.Parse("092ca0cf-a5ed-291d-0f20-3a1e1bba6c82");
    protected readonly Guid CommonUserId = Guid.Parse("11223344-5566-7788-9900-aabbccddeeff");

    protected IDisposable LoginAsAdmin()
    {
        return LoginAs(AdminId, "admin");
    }

    protected IDisposable LoginAsCommonUser()
    {
        return LoginAs(CommonUserId, "commonuser");
    }

    protected IDisposable LoginAsNotAuthenticatedUser()
    {
        return GetRequiredService<ICurrentPrincipalAccessor>().Change(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    protected IDisposable LoginAs(Guid userId, string userName)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(AbpClaimTypes.UserId, userId.ToString()),
            new Claim(AbpClaimTypes.UserName, userName),
            new Claim(AbpClaimTypes.Name, userName),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        }, "TestAuth");

        if (userId == AdminId)
        {
            identity.AddClaim(new Claim(AbpClaimTypes.Role, "admin"));
        }

        var principal = new ClaimsPrincipal(identity);
        
        return GetRequiredService<ICurrentPrincipalAccessor>().Change(principal);
    }
}
