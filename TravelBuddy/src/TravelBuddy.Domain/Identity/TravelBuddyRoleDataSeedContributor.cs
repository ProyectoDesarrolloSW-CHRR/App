using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace TravelBuddy.Identity;

public class TravelBuddyRoleDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IdentityRoleManager _roleManager;
    private readonly IGuidGenerator _guidGenerator;

    public TravelBuddyRoleDataSeedContributor(
        IIdentityRoleRepository roleRepository,
        IdentityRoleManager roleManager,
        IGuidGenerator guidGenerator)
    {
        _roleRepository = roleRepository;
        _roleManager = roleManager;
        _guidGenerator = guidGenerator;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        await EnsureRoleExistsAsync("user", isDefault: false, isPublic: true, isStatic: true);
    }

    private async Task EnsureRoleExistsAsync(string roleName, bool isDefault, bool isPublic, bool isStatic)
    {
        if (await _roleRepository.FindByNormalizedNameAsync(roleName.ToUpperInvariant()) != null)
        {
            return;
        }

        var role = new IdentityRole(_guidGenerator.Create(), roleName)
        {
            IsDefault = isDefault,
            IsPublic = isPublic,
            IsStatic = isStatic,
        };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Failed to create role '{roleName}': {errors}");
        }
    }
}
