using JetBrains.Annotations;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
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
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("User must be logged in to create a calification.");
            }

            var existing = await _repository.FirstOrDefaultAsync(
                c => c.CreatorId == _currentUser.Id && c.DestinationId == input.DestinationId
            );

            if (existing != null)
            {
                throw new BusinessException("TravelBuddy:DuplicateCalification")
                    .WithData("message", "You have already rated this destination");
            }

            var calification = ObjectMapper.Map<CreateUpdateCalificationDTO, Calification>(input);
            calification.UserId = _currentUser.Id.Value;

            await _repository.InsertAsync(calification);

            return ObjectMapper.Map<Calification, CalificationDTO>(calification);
        }

        public override async Task<CalificationDTO> UpdateAsync(Guid id, CreateUpdateCalificationDTO input)
        { 
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to update a calification.");
            }

            var calification = await _repository.GetAsync(id);

            if (calification.CreatorId != _currentUser.Id)
            {
                throw new AbpAuthorizationException("You are not authorized to update this calification.");
            }

            ObjectMapper.Map(input, calification);
            await _repository.UpdateAsync(calification, autoSave: true);

            return ObjectMapper.Map<Calification, CalificationDTO>(calification);
        }

        public override async Task<PagedResultDto<CalificationDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to update a calification.");
            }

            var queryable = await _repository.GetQueryableAsync();
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var items = await AsyncExecuter.ToListAsync(queryable);

            var calificationsDTOList = ObjectMapper.Map<List<Calification>, List<CalificationDTO>>(items);

            return new PagedResultDto<CalificationDTO>(totalCount, calificationsDTOList);
        }

        public async Task<PagedResultDto<CalificationDTO>> GetCalificationsByDestinationIdAsync(CalificationsRequestDTO calificationsRequestDTO)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see califications.");
            }

            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(c => c.DestinationId == calificationsRequestDTO.DestinationId);

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var userCalification = await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(c => c.UserId == _currentUser.Id.Value));
            var effectiveQueryable = userCalification != null
                ? queryable.Where(c => c.Id != userCalification.Id)
                : queryable;

            calificationsRequestDTO.PagingAndSorting.MaxResultCount = userCalification != null
                ? Math.Max(0, calificationsRequestDTO.PagingAndSorting.MaxResultCount - 1)
                : calificationsRequestDTO.PagingAndSorting.MaxResultCount;

            effectiveQueryable = ApplySorting(effectiveQueryable, calificationsRequestDTO.PagingAndSorting);
            effectiveQueryable = ApplyPaging(effectiveQueryable, calificationsRequestDTO.PagingAndSorting);

            var items = await AsyncExecuter.ToListAsync(effectiveQueryable);
            var calificationsDTOList = ObjectMapper.Map<List<Calification>, List<CalificationDTO>>(items);

            if (userCalification != null)
            {
                calificationsDTOList.Insert(0, ObjectMapper.Map<Calification, CalificationDTO>(userCalification));
            }

            return new PagedResultDto<CalificationDTO>
            {
                TotalCount = totalCount,
                Items = calificationsDTOList
            };
        }
        public override async Task<CalificationDTO> GetAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see califications.");
            }

            var calification = await _repository.GetAsync(id);

            return ObjectMapper.Map<Calification, CalificationDTO>(calification);
        }
        public async Task<float> GetAvgCalification(Guid destinationId)
        {
            var queryable = await _repository.GetQueryableAsync();
            var califications = queryable.Where(c => c.DestinationId == destinationId);
            var totalCount = await AsyncExecuter.CountAsync(califications);
            if (totalCount == 0)
            {
                return 0;
            }
            var sum = await AsyncExecuter.SumAsync(califications.Select(c => c.Rating));
            return (float)sum / totalCount;
        }

        public async Task<int> GetCalificationsCount(Guid destinationId)
        {
            var queryable = await _repository.GetQueryableAsync();
            var califications = queryable.Where(c => c.DestinationId == destinationId);
            var totalCount = await AsyncExecuter.CountAsync(califications);
            return totalCount;
        }
        public override async Task DeleteAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to delete a calification.");
            }

            var calification = await _repository.GetAsync(id);
            
            if (calification.CreatorId != _currentUser.Id)
            {
                throw new AbpAuthorizationException("You are not authorized to delete this calification.");
            }

            await _repository.DeleteAsync(id);
        }
        public async Task<PagedResultDto<CalificationDTO>> GetListForUser(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("User must be logged in to view califications.");
            }

            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(c => c.CreatorId == _currentUser.Id.Value);

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var items = await AsyncExecuter.ToListAsync(queryable);
            var calificationsDTOList = ObjectMapper.Map<List<Calification>, List<CalificationDTO>>(items);

            return new PagedResultDto<CalificationDTO> {
                TotalCount = totalCount, 
                Items = calificationsDTOList
            };
        }
    }
}
