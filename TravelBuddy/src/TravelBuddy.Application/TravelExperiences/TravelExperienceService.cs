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
using Volo.Abp.Guids;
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
        private readonly IGuidGenerator _guidGenerator;
        public TravelExperienceService(IRepository<TravelExperience, Guid> repository, ICurrentUser currentUser, IGuidGenerator guidGenerator)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
            _guidGenerator = guidGenerator;
        }

        public override async Task<TravelExperienceDTO> CreateAsync(
            CreateUpdateTravelExperienceDTO dto)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create a travel experience");
            }

            var experience = new TravelExperience(
                _guidGenerator.Create(),
                _currentUser.GetId(),
                dto.DestinationId,
                dto.Comment,
                _guidGenerator
            );

            foreach (var imageUrl in dto.Images ?? Enumerable.Empty<string>())
            {
                experience.AddImage(imageUrl);
            }

            await Repository.InsertAsync(experience, autoSave: true);

            return ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(experience);
        }
    }
}