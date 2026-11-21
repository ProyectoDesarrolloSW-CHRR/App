using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.FavoriteDestinations
{
    public interface IFavDestinationService :
        ICrudAppService<
            FavDestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateFavDestinationDTO>
    {

        public Task<PagedResultDto<FavDestinationDetailDTO>> GetFavDestinationsForUser(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto);
        public Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid destinationId);
    }
}
