using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TravelBuddy.Errors;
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

namespace TravelBuddy.FavoriteDestinations
{
    [Authorize]
    public class FavDestinationService : CrudAppService<
            FavDestination,
            FavDestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateFavDestinationDTO>,
            IFavDestinationService
    {
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<FavDestination, Guid> _repository;
        public FavDestinationService(IRepository<FavDestination, Guid> repository, ICurrentUser currentUser)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async override Task<FavDestinationDTO> CreateAsync(CreateFavDestinationDTO input)
        {
            await EnsureFavDestinationNotDuplicated(input);

            var favDestination = ObjectMapper.Map<CreateFavDestinationDTO, FavDestination>(input);
            favDestination.UserId = _currentUser.GetId();

            await _repository.InsertAsync(favDestination);

            return ObjectMapper.Map<FavDestination, FavDestinationDTO>(favDestination);
        }    
        public async override Task DeleteAsync(Guid id)
        {
            var existing = await _repository.GetAsync(id);

            EnsureUserIsOwner(existing);

            await _repository.DeleteAsync(id);
        }
        [RemoteService(false)]
        public override async Task<FavDestinationDTO> UpdateAsync(Guid id, CreateFavDestinationDTO input)
        {
            return await base.UpdateAsync(id, input);
        }
        public async Task<PagedResultDto<FavDestinationDetailDTO>> GetFavDestinationsForUser(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto)
        {
            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(f => f.UserId == _currentUser.GetId());

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new PagedResultDto<FavDestinationDetailDTO>();

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var favDestList = await AsyncExecuter.ToListAsync(queryable);

            var favDestDTOList = ObjectMapper.Map<List<FavDestination>, List<FavDestinationDetailDTO>>(favDestList);

            return new PagedResultDto<FavDestinationDetailDTO>
            {
                TotalCount = totalCount,
                Items = favDestDTOList
            };
        }
        public async Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid destinationId)
        {
            var favDest = await _repository.FirstOrDefaultAsync(f => f.UserId == _currentUser.GetId() && f.DestinationId == destinationId);
            return favDest != null ? ObjectMapper.Map<FavDestination, FavDestinationDTO>(favDest) : new FavDestinationDTO();
        }
        private async Task EnsureFavDestinationNotDuplicated(CreateFavDestinationDTO input)
        {
            var existing = await _repository.FirstOrDefaultAsync(f => f.CreatorId == _currentUser.GetId() && f.DestinationId == input.DestinationId);

            if (existing != null)
            {
                throw new BusinessException(ErrorNames.DuplicateFavoriteDestinationCode)
                                .WithData("message", ErrorNames.DuplicateFavoriteDestination);
            }
        }
        private void EnsureUserIsOwner(FavDestination favDestination)
        {
            if (favDestination.CreatorId != _currentUser.GetId())
            {
                throw new AbpAuthorizationException(ErrorNames.UserIsNotOwner);
            }
        }
    }
}
