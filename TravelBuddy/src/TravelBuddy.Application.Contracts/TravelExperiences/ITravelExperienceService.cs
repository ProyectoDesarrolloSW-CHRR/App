using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.TravelExperiences
{
    public interface ITravelExperienceService : ICrudAppService<
            TravelExperienceDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateTravelExperienceDTO
    >
    {
        public Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesByKeyword(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,string keyWord);
        public Task<PagedResultDto<TravelExperienceDTO>> GetTravelExperiencesByDestinationId(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,Guid destinationId);
        public Task<PagedResultDto<TravelExperienceDTO>> GetListForUser(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto, Guid userId);

        public Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesByAppreciation(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto, Appreciation appreciation);
    }
}