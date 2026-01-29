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
        private readonly IRepository<KeyWord, Guid> _keyWordRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IGuidGenerator _guidGenerator;
        public TravelExperienceService(
            IRepository<TravelExperience, Guid> repository, 
            ICurrentUser currentUser, 
            IRepository<TravelExperienceImage, Guid> imageRepository,
            IRepository<KeyWord, Guid> keyWordRepository,
            IGuidGenerator guidGenerator)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
            _keyWordRepository = keyWordRepository;
            _imageRepository = imageRepository;
            _guidGenerator = guidGenerator;
        }

        public override async Task<TravelExperienceDTO> CreateAsync(CreateUpdateTravelExperienceDTO dto)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException("You must be logged in to create a travel experience");
            }

            if (dto.Comment == string.Empty && dto.Images.Count == 0 && dto.KeyWords.Count == 0)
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

            foreach (var keyWord in dto.KeyWords ?? Enumerable.Empty<string>())
            {
                experience.AddKeyWord(keyWord);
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
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var travelExperience = await _repository.FindAsync(id);

            if (travelExperience == null)
            {
                throw new EntityNotFoundException(typeof(TravelExperience), id);
            }

            var images = await _imageRepository.GetListAsync(
                i => i.TravelExperienceId == id);

            var keyWords = await _keyWordRepository.GetListAsync(
                k => k.TravelExperienceId == id);

            return new TravelExperienceDTO
            {
                Id = travelExperience.Id,
                UserId = travelExperience.UserId,
                DestinationId = travelExperience.DestinationId,
                Comment = travelExperience.Comment,

                Images = images
                    .Select(i => new TravelExperienceImageDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),

                KeyWords = keyWords
                    .Select(k => new KeyWordDTO
                    {
                        Id = k.Id,
                        word = k.word
                    })
                    .ToList()
            };
        }
        public override async Task<PagedResultDto<TravelExperienceDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var travelExperiences = await _repository.GetListAsync();
            var totalCount = travelExperiences.Count;

            var experienceIds = travelExperiences.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            var result = travelExperiences.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                Comment = te.Comment,
                UserId = te.UserId,
                DestinationId = te.DestinationId,

                Images = images
                    .Where(i => i.TravelExperienceId == te.Id)
                    .Select(i => new TravelExperienceImageDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),

                KeyWords = keyWords
                    .Where(k => k.TravelExperienceId == te.Id)
                    .Select(k => new KeyWordDTO
                    {
                        Id = k.Id,
                        word = k.word
                    })
                    .ToList()
            }).ToList();

            return new PagedResultDto<TravelExperienceDTO>(totalCount, result);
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

            experience.Images.Clear(); 

            foreach (var imageUrl in dto.Images ?? Enumerable.Empty<string>())
            {
                experience.AddImage(imageUrl);
            }

            experience.KeyWords.Clear();

            foreach (var keyWord in dto.KeyWords ?? Enumerable.Empty<string>())
            {
                experience.AddKeyWord(keyWord);
            }

            var travelExperience = await _repository.UpdateAsync(experience);

            return ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(travelExperience);
        }

        public async Task<List<TravelExperienceDTO>> GetTravelExperiencesByDestinationId(Guid destinationId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var travelExperiences = await _repository.GetListAsync(
                t => t.DestinationId == destinationId);

            if (!travelExperiences.Any())
            {
                return new List<TravelExperienceDTO>();
            }

            var experienceIds = travelExperiences.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            return travelExperiences.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,

                Images = images
                    .Where(i => i.TravelExperienceId == te.Id)
                    .Select(i => new TravelExperienceImageDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),

                KeyWords = keyWords
                    .Where(k => k.TravelExperienceId == te.Id)
                    .Select(k => new KeyWordDTO
                    {
                        Id = k.Id,
                        word = k.word
                    })
                    .ToList()
            }).ToList();
        }
        public async Task<List<TravelExperienceDTO>> GetListForUser(Guid userId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var travelExperiences = await _repository.GetListAsync(
                t => t.UserId == userId);

            if (!travelExperiences.Any())
            {
                return new List<TravelExperienceDTO>();
            }

            var experienceIds = travelExperiences.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            return travelExperiences.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,

                Images = images
                    .Where(i => i.TravelExperienceId == te.Id)
                    .Select(i => new TravelExperienceImageDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),

                KeyWords = keyWords
                    .Where(k => k.TravelExperienceId == te.Id)
                    .Select(k => new KeyWordDTO
                    {
                        Id = k.Id,
                        word = k.word
                    })
                    .ToList()
            }).ToList();
        }
    }
}