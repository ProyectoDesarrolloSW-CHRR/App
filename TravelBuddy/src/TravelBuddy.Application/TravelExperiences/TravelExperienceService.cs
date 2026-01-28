using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperienceService : CrudAppService<
        TravelExperience,
        TravelExperienceDTO,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateTravelExperienceDTO>,
        ITravelExperienceService
    {
        private readonly IRepository<TravelExperience, Guid> _repository;
        private readonly ICurrentUser _currentUser;
        public TravelExperienceService(IRepository<TravelExperience, Guid> repository, ICurrentUser currentUser)
            : base(repository) 
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public override async Task<TravelExperienceDTO> CreateAsync(CreateUpdateTravelExperienceDTO createUpdateTravelExperienceDTO)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create a travel experience");
            }

            var travelExperience = ObjectMapper.Map<CreateUpdateTravelExperienceDTO, TravelExperience>(createUpdateTravelExperienceDTO);
            travelExperience.UserId = _currentUser.Id.Value;

            foreach (var createUpdateImage in createUpdateTravelExperienceDTO.Images)
            {
                var image = ObjectMapper.Map<CreateUpdateTravelExperienceImageDTO, TravelExperienceImage>(createUpdateImage);
                travelExperience.AddImage(image);
            }

            await _repository.InsertAsync(travelExperience);

            return ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(travelExperience);
        }
    }
}
