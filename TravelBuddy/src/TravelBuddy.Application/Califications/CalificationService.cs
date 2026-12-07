using JetBrains.Annotations;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Califications;
using TravelBuddy.Errors;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TravelBuddy.Destinations
{
    [Authorize]
    public class CalificationService : CrudAppService<
        Calification,
        CalificationDTO,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCalificationDTO>,
        ICalificationService
    {
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<Calification, Guid> _repository;

        public CalificationService(IRepository<Calification, Guid> repository, ICurrentUser currentUser)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public override async Task<CalificationDTO> CreateAsync(CreateUpdateCalificationDTO input)
        {
            await EnsureCalificationIsNotDuplicated(input);

            var calification = ObjectMapper.Map<CreateUpdateCalificationDTO, Calification>(input);
            calification.UserId = _currentUser.GetId();

            await _repository.InsertAsync(calification);

            return ObjectMapper.Map<Calification, CalificationDTO>(calification);
        }
        public override async Task<CalificationDTO> UpdateAsync(Guid id, CreateUpdateCalificationDTO input)
        {
            var calification = await _repository.GetAsync(id);

            EnsureUserIsOwner(calification);

            ObjectMapper.Map(input, calification);
            await _repository.UpdateAsync(calification, autoSave: true);

            return ObjectMapper.Map<Calification, CalificationDTO>(calification);
        }
        public override async Task DeleteAsync(Guid id)
        {
            var calification = await _repository.GetAsync(id);

            EnsureUserIsOwner(calification);

            await _repository.DeleteAsync(id);
        }
        public async Task<PagedResultDto<CalificationDTO>> GetCalificationsByDestinationIdAsync(CalificationsRequestDTO calificationsRequestDTO)
        {
            var queryable = await _repository.GetQueryableAsync();

            queryable = queryable.Where(c => c.DestinationId == calificationsRequestDTO.DestinationId);
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new PagedResultDto<CalificationDTO>();

            var currentUserId = _currentUser.Id;
            var userCalification = currentUserId.HasValue
                ? await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(c => c.UserId == currentUserId.Value))
                : null;

            List<Calification> items;
            if (userCalification == null)
            {
                queryable = ApplySorting(queryable, calificationsRequestDTO.PagingAndSorting);
                queryable = ApplyPaging(queryable, calificationsRequestDTO.PagingAndSorting);
                items = await AsyncExecuter.ToListAsync(queryable);
            }
            else
            {
                var skipCount = calificationsRequestDTO.PagingAndSorting.SkipCount;
                var maxResultCount = calificationsRequestDTO.PagingAndSorting.MaxResultCount;

                var othersQuery = ApplySorting(
                    queryable.Where(c => c.Id != userCalification.Id),
                    calificationsRequestDTO.PagingAndSorting
                );

                if (skipCount == 0)
                {
                    items = new List<Calification>();
                    if (maxResultCount > 0)
                    {
                        items.Add(userCalification);
                        if (maxResultCount > 1)
                        {
                            var otherItems = await AsyncExecuter.ToListAsync(othersQuery.Take(maxResultCount - 1));
                            items.AddRange(otherItems);
                        }
                    }
                }
                else
                {
                    items = await AsyncExecuter.ToListAsync(
                        othersQuery.Skip(skipCount - 1).Take(maxResultCount)
                    );
                }
            }

            var calificationsDTOList = ObjectMapper.Map<List<Calification>, List<CalificationDTO>>(items);
            
            return new PagedResultDto<CalificationDTO>
            {
                TotalCount = totalCount,
                Items = calificationsDTOList
            };
        }
        public async Task<CalificationAverage> GetCalificationAverageForDestination(Guid destinationId)
        {
            var queryable = await _repository.GetQueryableAsync();

            var califications = queryable.Where(c => c.DestinationId == destinationId);

            var groupedRatings = await AsyncExecuter.ToListAsync(
                califications.GroupBy(c => c.Rating)
                             .Select(g => new
                             {
                                Rating = g.Key,
                                Count = g.Count()
                             })
            );

            var totalCount = groupedRatings.Sum(g => g.Count);

            return new CalificationAverage
            {
                TotalCount = totalCount,
                Average = totalCount > 0 ? groupedRatings.Sum(g => g.Rating * g.Count) / (float)totalCount : 0,
                OneStarCount = groupedRatings.FirstOrDefault(g => g.Rating == 1)?.Count ?? 0,
                TwoStarCount = groupedRatings.FirstOrDefault(g => g.Rating == 2)?.Count ?? 0,
                ThreeStarCount = groupedRatings.FirstOrDefault(g => g.Rating == 3)?.Count ?? 0,
                FourStarCount = groupedRatings.FirstOrDefault(g => g.Rating == 4)?.Count ?? 0,
                FiveStarCount = groupedRatings.FirstOrDefault(g => g.Rating == 5)?.Count ?? 0
            };
        }
        public async Task<PagedResultDto<CalificationDTO>> GetListForUser(PagedAndSortedResultRequestDto input)
        {
            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(c => c.CreatorId == _currentUser.GetId());

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new PagedResultDto<CalificationDTO>();

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var items = await AsyncExecuter.ToListAsync(queryable);
            var calificationsDTOList = ObjectMapper.Map<List<Calification>, List<CalificationDTO>>(items);

            return new PagedResultDto<CalificationDTO> {
                TotalCount = totalCount, 
                Items = calificationsDTOList
            };
        }
        private async Task EnsureCalificationIsNotDuplicated(CreateUpdateCalificationDTO input)
        {
            var existing = await _repository.FirstOrDefaultAsync(
                c => c.CreatorId == _currentUser.GetId() && c.DestinationId == input.DestinationId
            );

            if (existing != null)
            {
                throw new BusinessException(ErrorNames.DuplicateCalificationCode)
                            .WithData("message", ErrorNames.DuplicateCalification);
            }
        }
        private void EnsureUserIsOwner(Calification calification)
        {
            if (calification.CreatorId != _currentUser.Id)
            {
                throw new AbpAuthorizationException(ErrorNames.UserIsNotOwner);
            }
        }
      }
}
