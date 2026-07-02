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
        private readonly IIdentityUserRepository _identityUserRepository;
        private readonly IBlobContainer<ProfilePhotoResult> _blobContainer;
        private readonly IdentityUserManager _userManager;

        protected ProfileAppService_Tests()
        {
            _currentUser = GetRequiredService<ICurrentUser>();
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
            _currentUser.IsAuthenticated.Returns(false);

            var user = new PublicProfileDTO
            {
                Id = Guid.NewGuid(),
                UserName = "Test",
            };

            var identityUser = new IdentityUser(user.Id, user.UserName, "test@email.com");

            _identityUserRepository.GetAsync(user.Id).Returns(identityUser);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
            {
                await profileService.GetProfileAsync(user.Id);
            });

            exception.ShouldNotBeNull();
            exception.Message.ShouldBe("You must be logged in to see other profiles");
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

            _identityUserRepository.GetListAsync(
                sorting: "UserName",
                filter: "Test",
                maxResultCount: 10,
                skipCount: 0
            ).Returns(identityUsers);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfilesByUsernameAsync("Test", 0);

            result.ShouldNotBeNull();
            result.ShouldNotBeEmpty();
            result.Count.ShouldBe(2);
            result[0].ShouldNotBeNull();
            result[0].UserName.ShouldMatch("Test");
            result[1].ShouldNotBeNull();
            result[1].UserName.ShouldMatch("Test");
        }

        [Fact]
        public async Task Should_Get_An_Empty_List_Of_Users_When_Username_Does_Not_Match()
        {
            _currentUser.IsAuthenticated.Returns(true);

            var identityUsers = new List<IdentityUser>();

            _identityUserRepository.GetListAsync(
                sorting: "UserName",
                filter: "Test",
                maxResultCount: 10,
                skipCount: 0
            ).Returns(identityUsers);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.GetProfilesByUsernameAsync("Test", 0);

            result.ShouldNotBeNull();
            result.ShouldBeEmpty();
        }

        [Fact]
        public async Task Should_Throw_Auth_Exception_On_UpdateAsync_When_Not_Authenticated()
        {
            _currentUser.IsAuthenticated.Returns(false);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
            {
                await profileService.UpdateAsync(new UpdateProfileDTO { Name = "New Name" });
            });

            exception.ShouldNotBeNull();
            exception.Message.ShouldBe("User must be logged in");
        }

        [Fact]
        public async Task Should_Update_Preferences_Only_Without_Requiring_Personal_Data()
        {
            var userId = Guid.NewGuid();
            _currentUser.IsAuthenticated.Returns(true);
            _currentUser.GetId().Returns(userId);

            var identityUser = new IdentityUser(userId, "testuser", "test@email.com");
            _identityUserRepository.GetAsync(userId).Returns(identityUser);

            var profileService = new ProfileAppService(_identityUserRepository, _currentUser, _blobContainer, _userManager);

            var result = await profileService.UpdateAsync(new UpdateProfileDTO
            {
                ByMail = true,
                ByScreen = false,
                WeeklySummary = true
            });

            result.ShouldNotBeNull();
            result.ByMail.ShouldBeTrue();
            result.WeeklySummary.ShouldBeTrue();
        }
    }
}
