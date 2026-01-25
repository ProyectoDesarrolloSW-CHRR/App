using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Users;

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
    }
}
