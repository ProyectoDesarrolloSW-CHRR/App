using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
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
    private readonly IBlobContainer<ProfilePhotoResult> _blobContainer;

    public ProfileAppService(IIdentityUserRepository userRepository, ICurrentUser currentUser, IBlobContainer<ProfilePhotoResult> blobContainer)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
        _blobContainer = blobContainer;
    }

    public async Task<PublicProfileDTO> GetProfileAsync(Guid id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var user = await _userRepository.GetAsync(id);

        return MapToDto(user);
    }

    public async Task UpdatePreferences(bool byMail, bool byScreen, bool weekly)
    {
        var user = await _userRepository.GetAsync(_currentUser.GetId());

        user.SetProperty("NotificationByMail", byMail);
        user.SetProperty("NotificationByScreen", byScreen);
        user.SetProperty("WeeklySummary", weekly);

        await _userRepository.UpdateAsync(user);
    }

    public async Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName)
    {
        if (!_currentUser.IsAuthenticated)
            throw new AbpAuthorizationException("User must be logged in");

        var user = await _userRepository.FindByNormalizedUserNameAsync(
            userName.ToUpperInvariant()
        );

        if (user == null)
            throw new EntityNotFoundException(typeof(IdentityUser), userName);

        return MapToDto(user);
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

        return users.Select(user => MapToDto(user)).ToList();
    }

    [RemoteService(false)]
    public async Task UploadProfilePhotoAsync(
        byte[] content,
        string fileName,
        string contentType)
    {
        if (!_currentUser.IsAuthenticated)
            throw new AbpAuthorizationException("User must be logged in");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
            throw new BusinessException("Only PNG or JPG allowed");

        var user = await _userRepository.GetAsync(_currentUser.GetId());

        var blobName = $"{user.Id}{extension}";

        await _blobContainer.SaveAsync(
            blobName,
            content,
            overrideExisting: true
        );

        user.SetProperty("ProfilePhoto", blobName);
        user.SetProperty("ProfilePhotoContentType", contentType);

        await _userRepository.UpdateAsync(user);
    }

    [AllowAnonymous]
    [RemoteService(false)]
    public async Task<ProfilePhotoResult> GetProfilePhotoInternalAsync(Guid userId)
    {
        var user = await _userRepository.GetAsync(userId);
        var blobName = user.GetProperty<string>("ProfilePhoto");

        if (blobName == null)
            throw new EntityNotFoundException("Profile photo not found");

        var bytes = await _blobContainer.GetAllBytesAsync(blobName);
        var contentType = user.GetProperty<string>("ProfilePhotoContentType") ?? "application/octet-stream";

        return new ProfilePhotoResult
        {
            Content = bytes,
            ContentType = contentType
        };
    }

    private static PublicProfileDTO MapToDto(IdentityUser user)
    {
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
}