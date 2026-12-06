using AutoMapper.Internal.Mappers;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using System;
using System.Linq;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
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
                var destination = await CreateDestinationAsync(uow);

                var createCalificationDto = new CreateUpdateCalificationDTO
                {
                    DestinationId = destination.Id,
                    Rating = 5,
                    Comment = "First calification"
                };

                using (LoginAsNotAuthenticatedUser())
                {
                    var exception = await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
                    {
                        await _calificationService.CreateAsync(createCalificationDto);
                    });
                }

                await uow.CompleteAsync();
            }
        }

        [Fact]
        public async Task Should_Return_Current_User_Calification_First_On_Page_One_Only()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var currentUserId = await EnsureTestUserExistsAsync(uow);
                var destination = await CreateDestinationAsync(uow);
                var userRepository = uow.ServiceProvider.GetRequiredService<IRepository<IdentityUser, Guid>>();

                CalificationDTO userCalification;
                using (LoginAs(currentUserId, "testuser"))
                {
                    userCalification = await _calificationService.CreateAsync(new CreateUpdateCalificationDTO
                    {
                        DestinationId = destination.Id,
                        Rating = 5,
                        Comment = "Current user comment"
                    });
                }

                for (int i = 1; i <= 6; i++)
                {
                    var otherUserId = Guid.NewGuid();
                    await userRepository.InsertAsync(
                        new IdentityUser(otherUserId, $"otheruser{i}", $"otheruser{i}@test.com"),
                        autoSave: true
                    );

                    using (LoginAs(otherUserId, $"otheruser{i}"))
                    {
                        await _calificationService.CreateAsync(new CreateUpdateCalificationDTO
                        {
                            DestinationId = destination.Id,
                            Rating = (i % 5) + 1,
                            Comment = $"Other user comment {i}"
                        });
                    }
                }

                await uow.SaveChangesAsync();

                using (LoginAs(currentUserId, "testuser"))
                {
                    var page1 = await _calificationService.GetCalificationsByDestinationIdAsync(new CalificationsRequestDTO
                    {
                        DestinationId = destination.Id,
                        PagingAndSorting = new PagedAndSortedResultRequestDto
                        {
                            SkipCount = 0,
                            MaxResultCount = 5
                        }
                    });

                    page1.TotalCount.ShouldBe(7);
                    page1.Items.Count.ShouldBe(5);
                    page1.Items[0].Id.ShouldBe(userCalification.Id);
                    page1.Items[0].UserId.ShouldBe(currentUserId);

                    var page2 = await _calificationService.GetCalificationsByDestinationIdAsync(new CalificationsRequestDTO
                    {
                        DestinationId = destination.Id,
                        PagingAndSorting = new PagedAndSortedResultRequestDto
                        {
                            SkipCount = 5,
                            MaxResultCount = 5
                        }
                    });

                    page2.TotalCount.ShouldBe(7);
                    page2.Items.Count.ShouldBe(2);
                    page2.Items.ShouldNotContain(c => c.Id == userCalification.Id);

                    var allReturnedIds = page1.Items.Concat(page2.Items).Select(c => c.Id).ToList();
                    allReturnedIds.Distinct().Count().ShouldBe(7);
                }

                await uow.CompleteAsync();
            }
        }

        [Fact]
        public async Task Should_Page_Califications_Normally_When_User_Has_No_Comment()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var currentUserId = await EnsureTestUserExistsAsync(uow);
                var destination = await CreateDestinationAsync(uow);
                var userRepository = uow.ServiceProvider.GetRequiredService<IRepository<IdentityUser, Guid>>();

                for (int i = 1; i <= 6; i++)
                {
                    var otherUserId = Guid.NewGuid();
                    await userRepository.InsertAsync(
                        new IdentityUser(otherUserId, $"otheruser{i}", $"otheruser{i}@test.com"),
                        autoSave: true
                    );

                    using (LoginAs(otherUserId, $"otheruser{i}"))
                    {
                        await _calificationService.CreateAsync(new CreateUpdateCalificationDTO
                        {
                            DestinationId = destination.Id,
                            Rating = (i % 5) + 1,
                            Comment = $"Other user comment {i}"
                        });
                    }
                }

                await uow.SaveChangesAsync();

                using (LoginAs(currentUserId, "testuser"))
                {
                    var page1 = await _calificationService.GetCalificationsByDestinationIdAsync(new CalificationsRequestDTO
                    {
                        DestinationId = destination.Id,
                        PagingAndSorting = new PagedAndSortedResultRequestDto
                        {
                            SkipCount = 0,
                            MaxResultCount = 5
                        }
                    });

                    var page2 = await _calificationService.GetCalificationsByDestinationIdAsync(new CalificationsRequestDTO
                    {
                        DestinationId = destination.Id,
                        PagingAndSorting = new PagedAndSortedResultRequestDto
                        {
                            SkipCount = 5,
                            MaxResultCount = 5
                        }
                    });

                    page1.TotalCount.ShouldBe(6);
                    page1.Items.Count.ShouldBe(5);
                    page2.TotalCount.ShouldBe(6);
                    page2.Items.Count.ShouldBe(1);

                    var allReturnedIds = page1.Items.Concat(page2.Items).Select(c => c.Id).ToList();
                    allReturnedIds.Distinct().Count().ShouldBe(6);
                }

                await uow.CompleteAsync();
            }
        }
    }
}