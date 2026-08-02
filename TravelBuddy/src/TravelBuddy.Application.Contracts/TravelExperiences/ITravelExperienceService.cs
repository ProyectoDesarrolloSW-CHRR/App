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
        public Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiences(FilterTravelExperienceRequestDTO filter);
        public Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesForUser(FilterTravelExperiencesByUserRequestDTO filter);

        Task UploadImagesAsync(Guid travelExperienceId, List<ImageUploadInput> images);
        Task<TravelExperienceImageResult> GetImageInternalAsync(Guid travelExperienceId, Guid imageId);

    }
}