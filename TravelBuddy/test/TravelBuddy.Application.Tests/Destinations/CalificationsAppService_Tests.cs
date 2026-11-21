using AutoMapper.Internal.Mappers;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using System;
using System.Linq;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using Volo.Abp.Validation;
using Xunit;

namespace TravelBuddy.Destinations
{
    public abstract class CalificationsAppService_Tests<TStartupModule>: TravelBuddyApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly IDestinationAppService _destinationAppService;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly ICalificationService _calificationService;

        protected CalificationsAppService_Tests()
        {
            _destinationAppService = GetRequiredService<IDestinationAppService>();
            _unitOfWorkManager = GetRequiredService<IUnitOfWorkManager>();
            _calificationService = GetRequiredService<ICalificationService>();
            _currentUser = GetRequiredService<ICurrentUser>();
        }

        private async Task<Guid> EnsureTestUserExistsAsync(IUnitOfWork uow)
        {
            var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var userRepository = uow.ServiceProvider.GetRequiredService<IRepository<IdentityUser, Guid>>();

            var exists = await userRepository.AnyAsync(u => u.Id == userId);
            if (!exists)
            {
                await userRepository.InsertAsync(
                    new IdentityUser(userId, "testuser", "testuser@test.com"),
                    autoSave: true
                );
            }

            return userId;
        }

        private async Task<DestinationDTO> CreateDestinationAsync(IUnitOfWork uow)
        {
            var destination = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                }
            );

            await uow.SaveChangesAsync();
            return destination;
        }

        [Fact]
        public async Task Should_Create_Calification()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await EnsureTestUserExistsAsync(uow);

                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 5,
                    Comment = "Great place!"
                };

                var calification = await _calificationService.CreateAsync(createCalificationDto);

                calification.ShouldNotBeNull();
                calification.DestinationId.ShouldBe(destination.Id);
                calification.Rating.ShouldBe(5);
                calification.Comment.ShouldBe("Great place!");

                await uow.CompleteAsync();
            }
        }

        [Fact]
        public async Task Should_Create_Calification_With_Empty_Comment()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await EnsureTestUserExistsAsync(uow);

                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 4,
                    Comment = ""
                };

                var calification = await _calificationService.CreateAsync(createCalificationDto);

                calification.ShouldNotBeNull();
                calification.DestinationId.ShouldBe(destination.Id);
                calification.Rating.ShouldBe(4);
                calification.Comment.ShouldBe("");

                await uow.CompleteAsync();
            }
        }

        [Fact]
        public async Task Should_Not_Create_Calification_With_Rating_Out_Of_Range()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await EnsureTestUserExistsAsync(uow);

                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 6,
                    Comment = "Invalid rating"
                };

                var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
                {
                    await _calificationService.CreateAsync(createCalificationDto);
                });

                exception.ValidationErrors.ShouldContain(err => err.MemberNames.Contains("Rating"));
            }
        }

        [Fact]
        public async Task Should_Throw_Business_Exception_With_Duplicate_Calification()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await EnsureTestUserExistsAsync(uow);

                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 5,
                    Comment = "First calification"
                };

                var calification = await _calificationService.CreateAsync(createCalificationDto);
                calification.ShouldNotBeNull();

                var duplicateDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 4,
                    Comment = "Duplicate calification"
                };

                var exception = await Assert.ThrowsAsync<BusinessException>(async () =>
                {
                    await _calificationService.CreateAsync(duplicateDto);
                });

                exception.Code.ShouldBe("TravelBuddy:DuplicateCalification");

                await uow.CompleteAsync();
            }
        }

        [Fact]
        public async Task Should_Not_Create_Calification_With_An_Unauthorized_User()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                _currentUser.IsAuthenticated.Returns(false);

                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 5,
                    Comment = "First calification"
                };

                var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                {
                    await _calificationService.CreateAsync(createCalificationDto);
                });

                await uow.CompleteAsync();
            }
        }
    }
}