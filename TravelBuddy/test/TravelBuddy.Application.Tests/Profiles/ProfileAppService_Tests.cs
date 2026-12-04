using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Users;
using Xunit;

namespace TravelBuddy.Profiles
{
    public abstract class ProfileAppService_Tests<TStartupModule> : TravelBuddyApplicationTestBase<TStartupModule>
            where TStartupModule : IAbpModule
    {
        private readonly ICurrentUser _currentUser;
        private readonly IProfileAppService _profileAppService;
        private readonly IIdentityUserRepository _identityUserRepository;
        private readonly IBlobContainer<ProfilePhotoResult> _blobContainer;
        private readonly IdentityUserManager _userManager;

        protected ProfileAppService_Tests()
        {
            _currentUser = Substitute.For<ICurrentUser>();
            _currentUser.IsAuthenticated.Returns(true);
            _profileAppService = GetRequiredService<IProfileAppService>();
            _identityUserRepository = Substitute.For<IIdentityUserRepository>();
            _blobContainer = GetRequiredService<IBlobContainer<ProfilePhotoResult>>();
            _userManager = GetRequiredService<IdentityUserManager>();
        }

        [Fact]
        public async Task Should_Get_An_User_Searching_By_Id()
        {
            _currentUser.IsAuthenticated.Returns(true);

            var user = new PublicProfileDTO
            {
                Id = Guid.NewGuid(),
                UserName = "Test"
            };

            var identityUser = new IdentityUser(user.Id, user.UserName, "test@email.com");

            _identityUserRepository.GetAsync(user.Id).Returns(identityUser);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfileAsync(user.Id);

            result.ShouldNotBeNull();
            result.Id.ShouldBe(user.Id);
            result.UserName.ShouldBe(user.UserName);
        }

        [Fact]
        public async Task Should_Throw_Auth_Exception_With_No_Authenticated_User()
        {
            using (LoginAsNotAuthenticatedUser())
            {
                var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                {
                    await _profileAppService.GetProfileAsync(Guid.NewGuid());
                });

                exception.ShouldNotBeNull();
            }
        }

        [Fact]
        public async Task Should_Get_An_User_Searching_By_UserName()
        {
            _currentUser.IsAuthenticated.Returns(true);

            var user = new PublicProfileDTO
            {
                Id = Guid.NewGuid(),
                UserName = "Test",
            };

            var identityUser = new IdentityUser(user.Id, user.UserName, "test@email.com");

            _identityUserRepository.FindByNormalizedUserNameAsync(user.UserName.ToUpperInvariant()).Returns(identityUser);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfileByUserNameAsync(user.UserName);

            result.ShouldNotBeNull();
            result.Id.ShouldBe(user.Id);
            result.UserName.ShouldBe(user.UserName);
        }

        [Fact]
        public async Task Should_Get_A_List_Of_Users_Searching_By_Username()
        {
            _currentUser.IsAuthenticated.Returns(true);

            var users = new List<PublicProfileDTO>
            {
                new PublicProfileDTO { Id = Guid.NewGuid(), UserName = "Test" },
                new PublicProfileDTO { Id = Guid.NewGuid(), UserName = "Test2" }
            };

            var identityUsers = new List<IdentityUser>
            {
                new IdentityUser(users[0].Id, users[0].UserName, "test@email.com"),
                new IdentityUser(users[1].Id, users[1].UserName, "test2@email.com")
            };

            _identityUserRepository.GetListAsync().Returns(identityUsers);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfilesByUsernameAsync(new SearchProfileDTO
            {
                PartialUserName = "Test",
                PagingAndSorting = new Volo.Abp.Application.Dtos.PagedAndSortedResultRequestDto { SkipCount = 0, MaxResultCount = 10 }
            });

            result.ShouldNotBeNull();
            result.Items.ShouldNotBeEmpty();
            result.Items.Count.ShouldBe(2);
            result.Items[0].ShouldNotBeNull();
            result.Items[0].UserName.ShouldMatch("Test");
            result.Items[1].ShouldNotBeNull();
            result.Items[1].UserName.ShouldMatch("Test");
        }

        [Fact]
        public async Task Should_Get_An_Empty_List_Of_Users_When_Username_Does_Not_Match()
        {
            _currentUser.IsAuthenticated.Returns(true);

            var identityUsers = new List<IdentityUser>();

            _identityUserRepository.GetListAsync().Returns(identityUsers);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfilesByUsernameAsync(new SearchProfileDTO
            {
                PartialUserName = "Test",
                PagingAndSorting = new Volo.Abp.Application.Dtos.PagedAndSortedResultRequestDto { SkipCount = 0, MaxResultCount = 10 }
            });

            result.ShouldNotBeNull();
            result.Items.ShouldBeEmpty();
        }

        [Fact]
        public async Task Should_Throw_Auth_Exception_On_UpdateAsync_When_Not_Authenticated()
        {
            using (LoginAsNotAuthenticatedUser())
            {
                var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                {
                    await _profileAppService.UpdateAsync(new UpdateProfileDTO { Name = "New Name" });
                });

                exception.ShouldNotBeNull();
            }
        }

        [Fact]
        public async Task Should_Update_Preferences_Only_Without_Requiring_Personal_Data()
        {
            var userId = Guid.NewGuid();
            var identityUser = new IdentityUser(userId, $"testuser_{userId:N}", $"test_{userId:N}@email.com");
            (await _userManager.CreateAsync(identityUser, "Password123!")).Succeeded.ShouldBeTrue();

            using (LoginAs(userId, identityUser.UserName))
            {
                var result = await _profileAppService.UpdateAsync(new UpdateProfileDTO
                {
                    Name = "Test",
                    Surname = "User",
                    Email = identityUser.Email,
                    NotificationsEnabled = true,
                    ByMail = true,
                    ByScreen = false,
                    WeeklySummary = true
                });

                result.ShouldNotBeNull();
                result.ByMail.ShouldBeTrue();
                result.WeeklySummary.ShouldBeTrue();
            }
        }

        [Fact]
        public async Task ChangePassword_Should_Throw_When_Not_Authenticated()
        {
            using (LoginAsNotAuthenticatedUser())
            {
                var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                {
                    await _profileAppService.ChangePasswordAsync(new ChangePasswordDTO
                    {
                        CurrentPassword  = "OldPass1",
                        NewPassword      = "NewPass1",
                        ConfirmNewPassword = "NewPass1"
                    });
                });

                exception.ShouldNotBeNull();
            }
        }

        [Fact]
        public async Task ChangePassword_Should_Succeed_With_Correct_Current_Password()
        {
            var userId  = Guid.NewGuid();
            var initialPassword = "InitialPassword1!";
            var newPassword     = "NewPassword1!";

            var identityUser = new IdentityUser(userId, $"testuser_{userId:N}", $"test_{userId:N}@email.com");
            (await _userManager.CreateAsync(identityUser, initialPassword)).Succeeded.ShouldBeTrue();

            _currentUser.IsAuthenticated.Returns(true);
            _currentUser.Id.Returns(userId);

            var profileService = new ProfileAppService(
                _identityUserRepository, _currentUser, _blobContainer, _userManager);

            await profileService.ChangePasswordAsync(new ChangePasswordDTO
            {
                CurrentPassword   = initialPassword,
                NewPassword       = newPassword,
                ConfirmNewPassword = newPassword
            });

            var updatedUser = await _userManager.GetByIdAsync(userId);
            var passwordValid = await _userManager.CheckPasswordAsync(updatedUser, newPassword);
            passwordValid.ShouldBeTrue();
        }

        [Fact]
        public async Task ChangePassword_Should_Throw_UserFriendlyException_When_Current_Password_Is_Wrong()
        {
            var userId = Guid.NewGuid();
            var identityUser = new IdentityUser(userId, $"testuser_{userId:N}", $"test_{userId:N}@email.com");
            (await _userManager.CreateAsync(identityUser, "CorrectPassword1!")).Succeeded.ShouldBeTrue();

            _currentUser.IsAuthenticated.Returns(true);
            _currentUser.Id.Returns(userId);

            var profileService = new ProfileAppService(
                _identityUserRepository, _currentUser, _blobContainer, _userManager);

            var exception = await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(async () =>
            {
                await profileService.ChangePasswordAsync(new ChangePasswordDTO
                {
                    CurrentPassword    = "WrongPassword1!",
                    NewPassword        = "NewPassword1!",
                    ConfirmNewPassword = "NewPassword1!"
                });
            });

            exception.ShouldNotBeNull();
            exception.Message.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public async Task ChangePassword_Should_Throw_When_Input_Is_Null()
        {
            var userId = Guid.NewGuid();
            var identityUser = new IdentityUser(userId, $"testuser_{userId:N}", $"test_{userId:N}@email.com");
            (await _userManager.CreateAsync(identityUser, "CorrectPassword1!")).Succeeded.ShouldBeTrue();

            _currentUser.IsAuthenticated.Returns(true);
            _currentUser.Id.Returns(userId);

            var profileService = new ProfileAppService(
                _identityUserRepository, _currentUser, _blobContainer, _userManager);

            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await profileService.ChangePasswordAsync(null!);
            });
        }

        [Fact]
        public async Task DeleteAccount_Should_Throw_When_Not_Authenticated()
        {
            using (LoginAsNotAuthenticatedUser())
            {
                var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                {
                    await _profileAppService.DeleteAccountAsync();
                });

                exception.ShouldNotBeNull();
            }
        }

        [Fact]
        public async Task DeleteAccount_Should_Soft_Delete_Authenticated_User()
        {
            var userId = Guid.NewGuid();
            var identityUser = new IdentityUser(userId, $"testuser_{userId:N}", $"test_{userId:N}@email.com");
            await _userManager.CreateAsync(identityUser, "Password123!");

            _currentUser.IsAuthenticated.Returns(true);
            _currentUser.Id.Returns(userId);

            var profileService = new ProfileAppService(
                _identityUserRepository, _currentUser, _blobContainer, _userManager);

            await profileService.DeleteAccountAsync();

            var deletedUser = await _userManager.FindByIdAsync(userId.ToString());
            deletedUser.ShouldBeNull();
        }
    }
}
