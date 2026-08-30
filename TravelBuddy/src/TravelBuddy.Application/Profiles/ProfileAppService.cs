using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp;
using Volo.Abp.Account;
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
    private readonly IdentityUserManager _userManager;

    public ProfileAppService(
        IIdentityUserRepository userRepository,
        ICurrentUser currentUser,
        IBlobContainer<ProfilePhotoResult> blobContainer,
        IdentityUserManager userManager
    )
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
        _blobContainer = blobContainer;
        _userManager = userManager;
    }

    [Authorize(Roles = "admin")]
    public async Task<PublicProfileDTO> CreateAsync(CreateProfileDTO input)
    {
        var user = new IdentityUser(
            GuidGenerator.Create(),
            input.UserName,
            input.Email
        );

        user.Name = input.Name;
        user.Surname = input.Surname;

        user.SetProperty("NotificationsEnabled", false);
        user.SetProperty("NotificationByMail", false);
        user.SetProperty("NotificationByScreen", false);
        user.SetProperty("WeeklySummary", false);

        var result = await _userManager.CreateAsync(user, input.Password);
        result.CheckErrors();

        var targetRole = input.Role == "admin" ? "admin" : "user";
        (await _userManager.AddToRoleAsync(user, targetRole)).CheckErrors();

        return await MapToDtoAsync(user);
    }
    public async Task<PublicProfileDTO> GetProfileAsync(Guid id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var user = await _userRepository.GetAsync(id);
        
        return await MapToDtoAsync(user);
    }

    [AllowAnonymous]
    [RemoteService(false)]
    public async Task<PublicProfileDTO> GetProfileInternalAsync(Guid id)
    {
        var user = await _userRepository.GetAsync(id);
        return await MapToDtoAsync(user);
    }

    public async Task<PublicProfileDTO> UpdateAsync(UpdateProfileDTO input)
    {
        if (!_currentUser.IsAuthenticated)
            throw new AbpAuthorizationException("User must be logged in");

        if (input == null)
            throw new Exception("Input must not be null");

        var user = await _userRepository.GetAsync(_currentUser.GetId());

        if (!string.IsNullOrEmpty(input.Name)) user.Name = input.Name;
        if (!string.IsNullOrEmpty(input.Surname)) user.Surname = input.Surname;
        if (!string.IsNullOrEmpty(input.Email)) await _userManager.SetEmailAsync(user, input.Email);

        user.SetProperty("NotificationsEnabled", input.NotificationsEnabled);

        if (input.NotificationsEnabled)
        {
            user.SetProperty("NotificationByMail", input.ByMail);
            user.SetProperty("NotificationByScreen", input.ByScreen);
            user.SetProperty("WeeklySummary", input.WeeklySummary);
        } else
        {
            user.SetProperty("NotificationByMail", false);
            user.SetProperty("NotificationByScreen", false);
            user.SetProperty("WeeklySummary", false);
        }

        await _userManager.UpdateAsync(user);

        return await MapToDtoAsync(user);
    }
    public async Task UpdatePreferences(bool notificationsEnabled, bool byMail, bool byScreen, bool weekly)
    {
        var user = await _userRepository.GetAsync(_currentUser.GetId());

        user.SetProperty("NotificationsEnabled", notificationsEnabled);

        if (!notificationsEnabled)
        {
            user.SetProperty("NotificationByMail", false);
            user.SetProperty("NotificationByScreen", false);
            user.SetProperty("WeeklySummary", false);
        } else
        {
            user.SetProperty("NotificationByMail", byMail);
            user.SetProperty("NotificationByScreen", byScreen);
            user.SetProperty("WeeklySummary", weekly);
        }


        await _userRepository.UpdateAsync(user);
    }

    public async Task ChangePasswordAsync(ChangePasswordDTO input)
    {
        if (!_currentUser.IsAuthenticated)
            throw new AbpAuthorizationException("User must be logged in");

        if (input == null)
            throw new ArgumentNullException(nameof(input));

        var user = await _userManager.GetByIdAsync(_currentUser.GetId());

        var result = await _userManager.ChangePasswordAsync(
            user,
            input.CurrentPassword,
            input.NewPassword
        );

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new UserFriendlyException(errors);
        }
    }

    public async Task DeleteAccountAsync()
    {
        if (!_currentUser.IsAuthenticated)
            throw new AbpAuthorizationException("User must be logged in");

        var user = await _userManager.GetByIdAsync(_currentUser.GetId());

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new UserFriendlyException(errors);
        }
    }

    [Authorize(Roles = "admin")]
    public async Task<PublicProfileDTO> AdminUpdateUserAsync(
        Guid userId,
        AdminUpdateProfileDTO input)
    {
        if (input == null || (string.IsNullOrEmpty(input?.Surname)
            && string.IsNullOrEmpty(input?.Name)
            && string.IsNullOrEmpty(input?.Email)
            ))
            throw new Exception("At least name, surname, email or role must not be empty to update user");

        var user = await _userRepository.GetAsync(userId);

        if (!string.IsNullOrEmpty(input?.Name)) user.Name = input.Name;
        if (!string.IsNullOrEmpty(input?.Surname)) user.Surname = input.Surname;

        if (!string.IsNullOrEmpty(input?.Email)) await _userManager.SetEmailAsync(user, input.Email);

        var result = await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        (await _userManager.RemoveFromRolesAsync(user, roles)).CheckErrors();

        var newRole = input?.Role == "admin" ? "admin" : "user";
        (await _userManager.AddToRoleAsync(user, newRole)).CheckErrors();

        return await MapToDtoAsync(user);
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

        return await MapToDtoAsync(user);
    }
    public async Task<PagedResultDto<PublicProfileDTO>> GetProfilesByUsernameAsync(SearchProfileDTO searchProfileDTO)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException("You must be logged in to see other profiles");
        }
        var usersList = await _userRepository.GetListAsync();

        usersList = searchProfileDTO.PartialUserName != null
            ? usersList.Where(u => u.UserName.Contains(searchProfileDTO.PartialUserName, StringComparison.OrdinalIgnoreCase)).ToList()
            : usersList;

        var totalCount = usersList.Count;

        usersList = usersList
                .Skip(searchProfileDTO.PagingAndSorting.SkipCount)
                .Take(searchProfileDTO.PagingAndSorting.MaxResultCount)
                .ToList();

        var items = new List<PublicProfileDTO>();
        foreach (var u in usersList)
            items.Add(await MapToDtoAsync(u));

        return new PagedResultDto<PublicProfileDTO>
        {
            TotalCount = totalCount,
            Items = items
        };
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

    [Authorize(Roles = "admin")]
    [RemoteService(false)]
    public async Task UploadPhotoForUserAsync(
    Guid userId,
    byte[] content,
    string fileName,
    string contentType)
    {
        var user = await _userRepository.GetAsync(userId);

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
            throw new BusinessException("Only PNG or JPG allowed");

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

    private async Task<PublicProfileDTO> MapToDtoAsync(IdentityUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new PublicProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            NotificationsEnabled = user.GetProperty<bool>("NotificationsEnabled"),
            ProfilePhoto = user.GetProperty<string>("ProfilePhoto"),
            ByMail = user.GetProperty<bool>("NotificationByMail"),
            ByScreen = user.GetProperty<bool>("NotificationByScreen"),
            WeeklySummary = user.GetProperty<bool>("WeeklySummary"),
            Role = roles.Contains("admin") ? "admin" : "user",
        };
    }
}