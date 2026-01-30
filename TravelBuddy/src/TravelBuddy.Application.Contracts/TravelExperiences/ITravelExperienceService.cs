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
        public Task<List<TravelExperienceDTO>> FilterTravelExperiencesByKeyword(string keyWord);
        public Task<List<TravelExperienceDTO>> GetTravelExperiencesByDestinationId(Guid destinationId);
        public Task<List<TravelExperienceDTO>> GetListForUser(Guid userId);

        public Task<List<TravelExperienceDTO>> FilterTravelExperiencesByAppreciation(Appreciation appreciation);
    }
}