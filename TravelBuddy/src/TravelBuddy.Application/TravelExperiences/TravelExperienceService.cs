using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.ObjectMapping;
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
        private readonly IRepository<TravelExperienceImage, Guid> _imageRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IGuidGenerator _guidGenerator;
        public TravelExperienceService(
            IRepository<TravelExperience, Guid> repository, 
            ICurrentUser currentUser, 
            IRepository<TravelExperienceImage, Guid> imageRepository,
            IGuidGenerator guidGenerator)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
            _imageRepository = imageRepository;
            _guidGenerator = guidGenerator;
        }

        public override async Task<TravelExperienceDTO> CreateAsync(CreateUpdateTravelExperienceDTO dto)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create a travel experience");
            }

            if (dto.Comment == string.Empty && dto.Images.Count == 0)
            {
                throw new BusinessException("TravelBuddy:MissedInformation")
                                .WithData("message", "You must provide at least a comment or an image for your travel experience");
            }

            var experience = new TravelExperience (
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

        public override async Task DeleteAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to delete a travel experience");
            }
            var experience = await Repository.GetAsync(id);
            if (experience.UserId != _currentUser.GetId())
            {
                throw new AbpAuthorizationException("You can only delete your own travel experiences");
            }

            await base.DeleteAsync(id);
        }

        public override async Task<TravelExperienceDTO> GetAsync(Guid id)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see travel experiences");
            }

            var travelExperience = await _repository.GetAsync(id);

            var queryable = await _imageRepository.GetQueryableAsync();
            var images = queryable.Where(i => i.TravelExperienceId == travelExperience.Id);

            var travelExperienceDTO = ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(travelExperience);

            foreach (var image in images ?? Enumerable.Empty<TravelExperienceImage>())
            {
                var travelExperienceImageDTO = ObjectMapper.Map<TravelExperienceImage, TravelExperienceImageDTO>(image);
                travelExperienceDTO.Images.Add(travelExperienceImageDTO);
            }

            return travelExperienceDTO;
        }
    
        public override async Task<PagedResultDto<TravelExperienceDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperienceDTOList = ObjectMapper.Map<List<TravelExperience>, List<TravelExperienceDTO>>(items);

            foreach (var travelExperience in travelExperienceDTOList)
            {

                var imagesQueryable = await _imageRepository.GetQueryableAsync();
                var images = imagesQueryable.Where(i => i.TravelExperienceId == travelExperience.Id);

                foreach (var image in images ?? Enumerable.Empty<TravelExperienceImage>())
                {
                    var imageDTO = ObjectMapper.Map<TravelExperienceImage, TravelExperienceImageDTO>(image);
                    travelExperience?.Images?.Add(imageDTO);
                }
            }

            return new PagedResultDto<TravelExperienceDTO>(totalCount, travelExperienceDTOList);
        }

        public override async Task<TravelExperienceDTO> UpdateAsync(Guid id, CreateUpdateTravelExperienceDTO dto)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to update a travel experience");
            }

            var experience = await _repository.GetAsync(id);

            if (experience.UserId != _currentUser.GetId())
            {
                throw new AbpAuthorizationException("You cannot update other users travel experiences");
            }

            experience.Images = new List<TravelExperienceImage>();

            foreach (var imageUrl in dto.Images ?? Enumerable.Empty<string>())
            {
                experience.AddImage(imageUrl);
            }

            var travelExperience = await _repository.UpdateAsync(experience);

            return ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(travelExperience);
        }
        
        public async Task<List<TravelExperienceDTO>> GetTravelExperiencesByDestinationId(Guid destinationId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            var travelExperiences = queryable.Where(t => t.DestinationId == destinationId);

            var items = await AsyncExecuter.ToListAsync(travelExperiences);

            var travelExperienceDTOList = ObjectMapper.Map<List<TravelExperience>, List<TravelExperienceDTO>>(items);

            foreach (var travelExperience in travelExperienceDTOList)
            {

                var imagesQueryable = await _imageRepository.GetQueryableAsync();
                var images = imagesQueryable.Where(i => i.TravelExperienceId == travelExperience.Id);

                foreach (var image in images ?? Enumerable.Empty<TravelExperienceImage>())
                {
                    var imageDTO = ObjectMapper.Map<TravelExperienceImage, TravelExperienceImageDTO>(image);
                    travelExperience?.Images?.Add(imageDTO);
                }
            }

            return travelExperienceDTOList;
        }
        
        public async Task<List<TravelExperienceDTO>> GetListForUser(Guid userId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            var travelExperiences = queryable.Where(t => t.UserId == userId);

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperienceDTOs = ObjectMapper.Map<List<TravelExperience>, List<TravelExperienceDTO>>(items);
            
            foreach (var travelExperience in travelExperienceDTOs)
            {

                var imagesQueryable = await _imageRepository.GetQueryableAsync();
                var images = imagesQueryable.Where(i => i.TravelExperienceId == travelExperience.Id);

                foreach (var image in images ?? Enumerable.Empty<TravelExperienceImage>())
                {
                    var imageDTO = ObjectMapper.Map<TravelExperienceImage, TravelExperienceImageDTO>(image);
                    travelExperience?.Images?.Add(imageDTO);
                }
            }

            return travelExperienceDTOs;
        }
    }
}