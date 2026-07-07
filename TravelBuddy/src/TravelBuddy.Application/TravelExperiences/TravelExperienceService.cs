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
using static OpenIddict.Abstractions.OpenIddictConstants;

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
                dto.Appreciation
            );

            foreach (var imageUrl in dto.Images ?? Enumerable.Empty<string>())
            {
                experience.AddImage(_guidGenerator.Create(), imageUrl);
            }

            foreach (var keyWord in dto.KeyWords ?? Enumerable.Empty<string>())
            {
                experience.AddKeyWord(_guidGenerator.Create(), keyWord);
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
                AppreciationText = travelExperience.Appreciation.ToString(),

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
                AppreciationText = te.Appreciation.ToString(),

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
                throw new AbpAuthorizationException("You must be logged in");
            }

            var experience = await _repository.GetAsync(id);

            if (experience.UserId != _currentUser.GetId())
            {
                throw new AbpAuthorizationException("You cannot update other users travel experiences");
            }

            experience.DestinationId = dto.DestinationId;
            experience.Comment = dto.Comment;
            experience.Appreciation = dto.Appreciation;

            var images = await _imageRepository.GetListAsync(i => i.TravelExperienceId == id);
            foreach (var image in images)
            {
                await _imageRepository.DeleteAsync(image.Id);
            }

            if (dto.Images != null)
            {
                foreach (var imageUrl in dto.Images)
                {
                    experience.AddImage(_guidGenerator.Create(), imageUrl);
                }
            }

            var keyWords = await _keyWordRepository.GetListAsync(k => k.TravelExperienceId == id);
            foreach (var keyWord in keyWords)
            {
                await _keyWordRepository.DeleteAsync(keyWord.Id);
            }

            if (dto.KeyWords != null)
            {
                foreach (var keyWord in dto.KeyWords)
                {
                    experience.AddKeyWord(_guidGenerator.Create(), keyWord);
                }
            }

            var updated = await _repository.UpdateAsync(experience);

            return ObjectMapper.Map<TravelExperience, TravelExperienceDTO>(updated);
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesByKeyword(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,string keyWord)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var keyWords = await _keyWordRepository.GetListAsync(
                k => k.word.Contains(keyWord));
            
            if (!keyWords.Any())
            {
                return new PagedResultDto<TravelExperienceDTO>
                {
                    TotalCount = 0,
                    Items = new List<TravelExperienceDTO>()
                };
            }
            
            var experienceIds = keyWords.Select(k => k.TravelExperienceId).Distinct().ToList();
            
            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(te => experienceIds.Contains(te.Id));

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));
            
            var keyWordEntities = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperiencesDTOList = items.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,
                AppreciationText = te.Appreciation.ToString(),
                Images = images
                    .Where(i => i.TravelExperienceId == te.Id)
                    .Select(i => new TravelExperienceImageDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),
                KeyWords = keyWordEntities
                    .Where(k => k.TravelExperienceId == te.Id)
                    .Select(k => new KeyWordDTO
                    {
                        Id = k.Id,
                        word = k.word
                    })
                    .ToList()
            }).ToList();

            return new PagedResultDto<TravelExperienceDTO>
            {
                TotalCount = totalCount,
                Items = travelExperiencesDTOList
            };
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> GetTravelExperiencesByDestinationId(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,Guid destinationId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(te => te.DestinationId == destinationId);

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (!queryable.Any())
            {
                return new PagedResultDto<TravelExperienceDTO>
                {
                    TotalCount = 0,
                    Items = new List<TravelExperienceDTO>()
                };
            }

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var experienceIds = queryable.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperiencesDTOList = items.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,
                AppreciationText = te.Appreciation.ToString(),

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

            return new PagedResultDto<TravelExperienceDTO>
            {
               TotalCount = totalCount,
                Items = travelExperiencesDTOList
            };
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> GetListForUser(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,Guid userId)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(te => te.UserId == userId);

            if (!queryable.Any())
            {
                return new PagedResultDto<TravelExperienceDTO> 
                {
                    TotalCount = 0,
                    Items = new List<TravelExperienceDTO>()
                };
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var experienceIds = queryable.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperiencesDTOList = items.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,
                AppreciationText = te.Appreciation.ToString(),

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

            return new PagedResultDto<TravelExperienceDTO>
            {
                TotalCount = totalCount,
                Items = travelExperiencesDTOList
            };
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesByAppreciation(PagedAndSortedResultRequestDto pagedAndSortedResultRequestDto,Appreciation appreciation)
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new AbpAuthorizationException(
                    "You must be logged in to see travel experiences");
            }

            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(te => te.Appreciation == appreciation);

            if (!queryable.Any())
            {
                return new PagedResultDto<TravelExperienceDTO>
                {
                    TotalCount = 0,
                    Items = new List<TravelExperienceDTO>()
                };
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, pagedAndSortedResultRequestDto);
            queryable = ApplyPaging(queryable, pagedAndSortedResultRequestDto);

            var experienceIds = queryable.Select(t => t.Id).ToList();

            var images = await _imageRepository.GetListAsync(
                i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(
                k => experienceIds.Contains(k.TravelExperienceId));

            var items = await AsyncExecuter.ToListAsync(queryable);

            var travelExperiencesDTOList = items.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,
                AppreciationText = te.Appreciation.ToString(),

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

            return new PagedResultDto<TravelExperienceDTO>
            {
                TotalCount = totalCount,
                Items = travelExperiencesDTOList
            };
        }
    }
}