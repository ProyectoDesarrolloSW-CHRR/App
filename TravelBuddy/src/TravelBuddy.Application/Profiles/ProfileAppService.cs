using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using Volo.Abp.Identity;
using Microsoft.AspNetCore.Authorization;

namespace TravelBuddy.Profiles;

[Authorize] 
public class PublicUserAppService : ApplicationService
{
    private readonly IIdentityUserRepository _userRepository;

    public PublicUserAppService(IIdentityUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<PublicProfileDTO> GetProfileAsync(Guid id)
    {
        var user = await _userRepository.GetAsync(id);
        return new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName
        };
    }

    public async Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName)
    {
        var user = await _userRepository.FindByNormalizedUserNameAsync(userName);
        return new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName
        };
    }

    public async Task<List<PublicProfileDTO>> GetProfilesByUsernameAsync(string partialUserName)
{
    var users = await _userRepository.GetListAsync(
        sorting: "UserName", 
        filter: partialUserName, 
        maxResultCount: 10
    );

    return users.Select(user => new PublicProfileDTO
    {
        Id = user.Id,
        UserName = user.UserName
    }).ToList();
}
}