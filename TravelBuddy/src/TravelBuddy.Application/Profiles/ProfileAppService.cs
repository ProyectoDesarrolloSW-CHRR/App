using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.Errors;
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

    [Authorize(Roles = Roles.Admin)]
    public async Task<PublicProfileDTO> CreateAsync(CreateProfileDTO input)
    {
        var user = new IdentityUser(
            GuidGenerator.Create(),
            input.UserName,
            input.Email
        );

        user.Name = input.Name;
        user.Surname = input.Surname;

        user.SetProperty(CustomProperties.NotificationsEnabled, false);
        user.SetProperty(CustomProperties.ByMail, false);
        user.SetProperty(CustomProperties.ByScreen, false);
        user.SetProperty(CustomProperties.WeeklySummary, false);

        var result = await _userManager.CreateAsync(user, input.Password);
        result.CheckErrors();

        var targetRole = input.Role == Roles.Admin ? Roles.Admin : Roles.User;
        (await _userManager.AddToRoleAsync(user, targetRole)).CheckErrors();

        return await MapToDtoAsync(user);
    }
    public async Task<PublicProfileDTO> GetProfileAsync(Guid id)
    {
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
        EnsureParametersAreNotNullOrEmpty(input);

        var user = await _userRepository.GetAsync(_currentUser.GetId());

        if (!string.IsNullOrEmpty(input.Name)) user.Name = input.Name;
        if (!string.IsNullOrEmpty(input.Surname)) user.Surname = input.Surname;
        if (!string.IsNullOrEmpty(input.Email)) await _userManager.SetEmailAsync(user, input.Email);

        user.SetProperty(CustomProperties.NotificationsEnabled, input.NotificationsEnabled);

        if (input.NotificationsEnabled)
        {
            user.SetProperty(CustomProperties.ByMail, input.ByMail);
            user.SetProperty(CustomProperties.ByScreen, input.ByScreen);
            user.SetProperty(CustomProperties.WeeklySummary, input.WeeklySummary);
        } else
        {
            user.SetProperty(CustomProperties.ByMail, false);
            user.SetProperty(CustomProperties.ByScreen, false);
            user.SetProperty(CustomProperties.WeeklySummary, false);
        }

        var result = await _userManager.UpdateAsync(user);
        result.CheckErrors();

        return await MapToDtoAsync(user);
    }
    public async Task ChangePasswordAsync(ChangePasswordDTO input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var user = await _userManager.GetByIdAsync(_currentUser.GetId());

        await EnsurePasswordIsCorrect(user, input.CurrentPassword);
        EnsurePasswordAndConfirmPasswordMatch(input.NewPassword, input.ConfirmNewPassword);

        var result = await _userManager.ChangePasswordAsync(
            user,
            input.CurrentPassword,
            input.NewPassword
        );

        result.CheckErrors();
    }
    public async Task DeleteAccountAsync()
    {
        var user = await _userManager.GetByIdAsync(_currentUser.GetId());

        var result = await _userManager.DeleteAsync(user);

        result.CheckErrors();
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<PublicProfileDTO> AdminUpdateUserAsync(Guid userId, AdminUpdateProfileDTO input)
    {
        EnsureParametersAreNotNullOrEmptyAdmin(input);
        var user = await _userRepository.GetAsync(userId);

        if (!string.IsNullOrEmpty(input?.Name)) user.Name = input.Name;
        if (!string.IsNullOrEmpty(input?.Surname)) user.Surname = input.Surname;

        if (!string.IsNullOrEmpty(input?.Email)) await _userManager.SetEmailAsync(user, input.Email);

        var result = await _userManager.UpdateAsync(user);
        result.CheckErrors();

        var roles = await _userManager.GetRolesAsync(user);
        (await _userManager.RemoveFromRolesAsync(user, roles)).CheckErrors();

        var newRole = input?.Role == Roles.Admin ? Roles.Admin : "user";
        (await _userManager.AddToRoleAsync(user, newRole)).CheckErrors();

        return await MapToDtoAsync(user);
    }
    public async Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName)
    {
        var user = await _userRepository.FindByNormalizedUserNameAsync(userName.ToUpperInvariant());

        if (user == null)
        {
            throw new EntityNotFoundException(ErrorNames.UserNotFound);
        }   

        return await MapToDtoAsync(user);
    }
    public async Task<PagedResultDto<PublicProfileDTO>> GetProfilesByUsernameAsync(SearchProfileDTO searchProfileDTO)
    {
        var usersList = await _userRepository.GetListAsync();

        usersList = searchProfileDTO.PartialUserName != null
            ? usersList.Where(u => u.NormalizedUserName.Contains(searchProfileDTO.PartialUserName.ToUpperInvariant())).ToList()
            : usersList;

        var totalCount = usersList.Count;

        if (totalCount == 0) return new PagedResultDto<PublicProfileDTO>();

        var orderedUserList = usersList.OrderBy(u => u.NormalizedUserName);
       
        usersList = orderedUserList.Skip(searchProfileDTO.PagingAndSorting.SkipCount)
                                   .Take(searchProfileDTO.PagingAndSorting.MaxResultCount)
                                   .ToList();

        var items = new List<PublicProfileDTO>();

        foreach (var u in usersList)
        {
            items.Add(await MapToDtoAsync(u));
        }

        return new PagedResultDto<PublicProfileDTO>
        {
            TotalCount = totalCount,
            Items = items
        };
    }

    [RemoteService(false)]
    public async Task UploadProfilePhotoAsync(byte[] content, string fileName, string contentType)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        EnsureImageFormatIsValid(extension);
        
        var user = await _userRepository.GetAsync(_currentUser.GetId());

        var blobName = $"{user.Id}{extension}";

        await _blobContainer.SaveAsync(
            blobName,
            content,
            overrideExisting: true
        );

        user.SetProperty(CustomProperties.ProfilePhoto, blobName);
        user.SetProperty(CustomProperties.ProfilePhotoContentType, contentType);

        await _userRepository.UpdateAsync(user);
    }

    [AllowAnonymous]
    [RemoteService(false)]
    public async Task<ProfilePhotoResult> GetProfilePhotoInternalAsync(Guid userId)
    {
        var user = await _userRepository.GetAsync(userId);
        var blobName = user.GetProperty<string>(CustomProperties.ProfilePhoto);

        if (blobName == null) throw new EntityNotFoundException(ErrorNames.ProfilePhotoNotFound);

        var bytes = await _blobContainer.GetAllBytesAsync(blobName);
        var contentType = user.GetProperty<string>(CustomProperties.ProfilePhotoContentType) ?? "application/octet-stream";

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
            NotificationsEnabled = user.GetProperty<bool>(CustomProperties.NotificationsEnabled),
            ProfilePhoto = user.GetProperty<string>(CustomProperties.ProfilePhoto),
            ByMail = user.GetProperty<bool>(CustomProperties.ByMail),
            ByScreen = user.GetProperty<bool>(CustomProperties.ByScreen),
            WeeklySummary = user.GetProperty<bool>(CustomProperties.WeeklySummary),
            Role = roles.Contains(Roles.Admin) ? Roles.Admin : Roles.User,
        };
    }
    private void EnsurePasswordAndConfirmPasswordMatch(string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            throw new UserFriendlyException(ErrorNames.PasswordsDoNotMatch);
        }
    }
    private async Task EnsurePasswordIsCorrect(IdentityUser user, string password)
    {
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
        {
            throw new UserFriendlyException(ErrorNames.PasswordIncorrect);
        }
    }
    private void EnsureParametersAreNotNullOrEmptyAdmin(AdminUpdateProfileDTO input)
    {
        if (input == null || string.IsNullOrEmpty(input?.Surname) || string.IsNullOrEmpty(input?.Name) || string.IsNullOrEmpty(input?.Email))
            throw new ArgumentException(ErrorNames.LackOfUserParameters);
    }
    private void EnsureParametersAreNotNullOrEmpty(UpdateProfileDTO input)
    {
        if (input == null || string.IsNullOrEmpty(input?.Surname) || string.IsNullOrEmpty(input?.Name) || string.IsNullOrEmpty(input?.Email))
        {
            throw new ArgumentException(ErrorNames.LackOfUserParameters );
        }
    }
    private void EnsureImageFormatIsValid(string extension)
    {   
        if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
        {
            throw new BusinessException(ErrorNames.FormatNotValidCode)
                        .WithData("message", ErrorNames.FormatNotValid);
        }
    }
}