using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Threading;
using Volo.Abp.Users;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TravelBuddy.Destinations
{
    public class FavDestinationService : CrudAppService<
            FavDestination,
            FavDestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateFavDestinationDTO>,
            IFavDestinationService
    {
        private readonly ICurrentUser _currentUser;
        public FavDestinationService(IRepository<FavDestination, Guid> repository, ICurrentUser currentUser)
            : base(repository)
        {
            _currentUser = currentUser;
        }

        public async override Task<FavDestinationDTO> CreateAsync(CreateFavDestinationDTO input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("User must be logged in to add a destination to favourite list.");
            }

            var existing = await Repository.FirstOrDefaultAsync(f => f.CreatorId == _currentUser.Id && f.DestinationId == input.DestinationId);

            if (existing != null)
            {
                throw new BusinessException("TravelBuddy:DuplicateFavDestination")
                    .WithData("message", "You have already add to your favourite list this destination");
            }

            var favDestination = ObjectMapper.Map<CreateFavDestinationDTO, FavDestination>(input);
            favDestination.UserId = _currentUser.Id.Value;

            await Repository.InsertAsync(favDestination);

            return ObjectMapper.Map<FavDestination, FavDestinationDTO>(favDestination);
        }
    
        public async override Task DeleteAsync(Guid id)
        {
            if (!CurrentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to remove a destination from your favourite list");
            }

            var existing = await Repository.GetAsync(id);

            if (existing.CreatorId != _currentUser.Id)
            {
                throw new AbpAuthorizationException("You are not authorized to remove this destination from favourite list.");
            }

            await Repository.DeleteAsync(id);
        }

        public async override Task<FavDestinationDTO> GetAsync(Guid id)
        {
            if (!CurrentUser.IsAuthenticated) {
                throw new AbpAuthorizationException("You must be logged in to see favourite destinations");
            }

            var favDest = await Repository.GetAsync(id);

            return ObjectMapper.Map<FavDestination, FavDestinationDTO>(favDest);
        }

        public override async Task<PagedResultDto<FavDestinationDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to get favorite destinations.");
            }

            var queryable = await Repository.GetQueryableAsync();
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var items = await AsyncExecuter.ToListAsync(queryable);

            var favDestinationDTOList = ObjectMapper.Map<List<FavDestination>, List<FavDestinationDTO>>(items);

            return new PagedResultDto<FavDestinationDTO>(totalCount, favDestinationDTOList);
        }

        public async Task<PagedResultDto<FavDestinationDTO>> GetFavDestinationsForUser(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see your favourite destinations list");
            }


            var queryable = await Repository.GetQueryableAsync();
            queryable = queryable.Where(f => f.UserId == _currentUser.Id);

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var favDestList = await AsyncExecuter.ToListAsync(queryable);

            var favDestDTOList = ObjectMapper.Map<List<FavDestination>, List<FavDestinationDTO>>(favDestList);

            return new PagedResultDto<FavDestinationDTO>
            {
                TotalCount = totalCount,
                Items = favDestDTOList
            };
        }

        public async Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid destinationId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see if a destination is in favourite list");
            }

            try
            {
                var favDest = await Repository.FirstOrDefaultAsync(f => f.UserId == _currentUser.Id && f.DestinationId == destinationId);
                if (favDest == null)
                {
                    return new FavDestinationDTO();
                }

                return ObjectMapper.Map<FavDestination, FavDestinationDTO>(favDest);
            } catch (EntityNotFoundException)
            {
                return new FavDestinationDTO();
            }
        }

        [RemoteService(false)]
        public override async Task<FavDestinationDTO> UpdateAsync(Guid id, CreateFavDestinationDTO input)
        {
            return await base.UpdateAsync(id, input);
        }
    }
}
