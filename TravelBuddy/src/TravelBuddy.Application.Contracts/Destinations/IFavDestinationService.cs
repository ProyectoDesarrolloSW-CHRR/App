using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Destinations
{
    public interface IFavDestinationService :
        ICrudAppService<
            FavDestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateFavDestinationDTO>
    {

        public Task<List<FavDestinationDTO>> GetFavDestinationsForUser();

        public Task<FavDestinationDTO> GetDestinationInFavouriteList(Guid destinationId);
    }
}
