using System;
using System.Threading.Tasks;
using TravelBuddy.Profiles;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace TravelBuddy;

public class TestUserDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly ICurrentTenant _currentTenant;
    private readonly IIdentityUserRepository _userRepository;

    public TestUserDataSeedContributor(
        ICurrentTenant currentTenant,
        IIdentityUserRepository userRepository)
    {
        _currentTenant = currentTenant;
        _userRepository = userRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context?.TenantId))
        {
            await EnsureUserAsync(
                Guid.Parse("2e701e62-0953-4dd3-910b-dc6cc93ccb0d"),
                "testadmin",
                "testadmin@abp.io",
                notificationsEnabled: true);

            await EnsureUserAsync(
                Guid.Parse("092ca0cf-a5ed-291d-0f20-3a1e1bba6c82"),
                "adminuser",
                "adminuser@abp.io",
                notificationsEnabled: true);

            await EnsureUserAsync(
                Guid.Parse("11223344-5566-7788-9900-aabbccddeeff"),
                "commonuser",
                "commonuser@abp.io",
                notificationsEnabled: true);
        }
    }

    private async Task EnsureUserAsync(Guid id, string userName, string email, bool notificationsEnabled)
    {
        if (await _userRepository.FindAsync(id) == null)
        {
            var user = new IdentityUser(id, userName, email);
            user.SetProperty(CustomProperties.NotificationsEnabled, notificationsEnabled);
            await _userRepository.InsertAsync(user, autoSave: true);
        }
    }
}
