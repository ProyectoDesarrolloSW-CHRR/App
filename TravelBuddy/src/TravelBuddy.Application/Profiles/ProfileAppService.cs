using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using static Volo.Abp.Identity.Settings.IdentitySettingNames;

namespace TravelBuddy.Profiles;

[Authorize] 
public class ProfileAppService : ApplicationService, IProfileAppService
{
    private readonly IIdentityUserRepository _userRepository;
    private readonly ICurrentUser _currentUser;

    public ProfileAppService(IIdentityUserRepository userRepository, ICurrentUser currentUser)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
    }

    public async Task<PublicProfileDTO> GetProfileAsync(Guid id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var user = await _userRepository.GetAsync(id);
        return new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            ProfilePhoto = user.GetProperty<string>("ProfilePhoto"),
            ByMail = user.GetProperty<bool>("NotificationByMail"),
            ByScreen = user.GetProperty<bool>("NotificationByScreen"),
            WeeklySummary = user.GetProperty<bool>("WeeklySummary"),
        };
    }

    public async Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var user = await _userRepository.FindByNormalizedUserNameAsync(userName);
        return new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            ProfilePhoto = user.GetProperty<string>("ProfilePhoto"),
            ByMail = user.GetProperty<bool>("NotificationByMail"),
            ByScreen = user.GetProperty<bool>("NotificationByScreen"),
            WeeklySummary = user.GetProperty<bool>("WeeklySummary"),
        };
    }

    public async Task<List<PublicProfileDTO>> GetProfilesByUsernameAsync(string partialUserName, int skipCount = 0)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var users = await _userRepository.GetListAsync(
            sorting: "UserName", 
            filter: partialUserName, 
            maxResultCount: 10,
            skipCount: skipCount
        );

        return users.Select(user => new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            ProfilePhoto = user.GetProperty<string>("ProfilePhoto"),
            ByMail = user.GetProperty<bool>("NotificationByMail"),
            ByScreen = user.GetProperty<bool>("NotificationByScreen"),
            WeeklySummary = user.GetProperty<bool>("WeeklySummary"),
        }).ToList();
    }
}