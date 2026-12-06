using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;

using TravelBuddy.Destinations;
using TravelBuddy.Errors;
using TravelBuddy.Settings;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Users;

namespace TravelBuddy.TravelExperiences
{
    [Authorize]
    public class TravelExperienceService :
        CrudAppService<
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
        private readonly IBlobContainer<TravelExperienceImageResult> _blobContainer;


        public TravelExperienceService(
            IRepository<TravelExperience, Guid> repository,
            ICurrentUser currentUser,
            IRepository<TravelExperienceImage, Guid> imageRepository,
            IRepository<KeyWord, Guid> keyWordRepository,
            IGuidGenerator guidGenerator,
            IBlobContainer<TravelExperienceImageResult> blobContainer)
            : base(repository)
        {
            _repository = repository;
            _currentUser = currentUser;
            _imageRepository = imageRepository;
            _keyWordRepository = keyWordRepository;
            _guidGenerator = guidGenerator;
            _blobContainer = blobContainer;
        }

        [RemoteService(false)]
        public override async Task<TravelExperienceDTO> CreateAsync(CreateUpdateTravelExperienceDTO dto)
        {
            ValidateExperienceData(dto);

            var experienceId = _guidGenerator.Create();

            var experience = new TravelExperience(
                experienceId,
                _currentUser.GetId(),
                dto.DestinationId,
                dto.Comment ?? string.Empty,
                dto.Appreciation
            );

            foreach (var keyWord in dto.KeyWords ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(keyWord)) continue;

                experience.AddKeyWord(_guidGenerator.Create(), keyWord);
            }

            if (dto.Images != null && dto.Images.Count > 0)
            {
                await UploadImagesInternalAsync(experience, dto.Images, saveToRepository: false);
            }

            await _repository.InsertAsync(experience, autoSave: true);

            return await BuildTravelExperienceDtoAsync(experience);
        }

        [RemoteService(false)]
        public override async Task<TravelExperienceDTO> UpdateAsync(Guid id, CreateUpdateTravelExperienceDTO dto)
        {
            var experience = await _repository.GetAsync(id);

            EnsureOwner(experience);

            ValidateExperienceData(dto);

            experience.DestinationId = dto.DestinationId;
            experience.Comment = dto.Comment ?? string.Empty;
            experience.Appreciation = dto.Appreciation;

            var existingKeyWords = await _keyWordRepository.GetListAsync(k => k.TravelExperienceId == id);

            foreach (var keyWord in existingKeyWords)
            {
                await _keyWordRepository.DeleteAsync(keyWord.Id);
            }

            experience.ClearKeyWords();

            foreach (var keyWord in dto.KeyWords ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(keyWord)) continue;
                experience.AddKeyWord(_guidGenerator.Create(), keyWord);
            }

            var existingImages = await _imageRepository.GetListAsync(i => i.TravelExperienceId == id);

            var existingImageIds = dto.ExistingImageIds ?? new List<Guid>();
            var imagesToDelete = existingImages.Where(image => !existingImageIds.Contains(image.Id)).ToList();

            foreach (var image in imagesToDelete)
            {
                if (!string.IsNullOrWhiteSpace(image.ImageUrl))
                {
                    await _blobContainer.DeleteAsync(image.ImageUrl);
                }

                await _imageRepository.DeleteAsync(image.Id);
            }

            await _repository.UpdateAsync(experience, autoSave: true);

            if (dto.Images != null && dto.Images.Count > 0)
            {
                await UploadImagesInternalAsync(experience, dto.Images);
            }

            return await BuildTravelExperienceDtoAsync(experience);
        }
        public override async Task DeleteAsync(Guid id)
        {
            var experience = await _repository.GetAsync(id);

            EnsureOwner(experience);

            var images = await _imageRepository.GetListAsync(i => i.TravelExperienceId == id);

            foreach (var image in images)
            {
                if (!string.IsNullOrWhiteSpace(image.ImageUrl))
                {
                    await _blobContainer.DeleteAsync(image.ImageUrl);
                }

                await _imageRepository.DeleteAsync(image.Id);
            }

            var keyWords = await _keyWordRepository.GetListAsync(k => k.TravelExperienceId == id);

            foreach (var keyWord in keyWords)
            {
                await _keyWordRepository.DeleteAsync(keyWord.Id);
            }

            await _repository.DeleteAsync(id);
        }
        public override async Task<TravelExperienceDTO> GetAsync(Guid id)
        {
            var experience = await _repository.GetAsync(id);
            return await BuildTravelExperienceDtoAsync(experience);
        }
        public override async Task<PagedResultDto<TravelExperienceDTO>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            var queryable = await _repository.GetQueryableAsync();

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new PagedResultDto<TravelExperienceDTO>();

            queryable = ApplySorting(queryable, input);
            queryable = ApplyPaging(queryable, input);

            var experiences = await AsyncExecuter.ToListAsync(queryable);

            return await BuildTravelExperienceDtoListAsync(experiences, totalCount);
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiences(FilterTravelExperienceRequestDTO filter)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (filter.DestinationId != null && filter.DestinationId != Guid.Empty)
            {
                queryable = queryable.Where(te => te.DestinationId == filter.DestinationId);
            }

            if (!filter.KeyWord.IsNullOrWhiteSpace())
            {
                var keyWords = await _keyWordRepository.GetListAsync(k => k.Word.Contains(filter.KeyWord));

                var experienceIds = keyWords.Select(k => k.TravelExperienceId)
                                            .Distinct()
                                            .ToList();

                queryable = queryable.Where(te => experienceIds.Contains(te.Id));
            }

            if (filter.Appreciation.HasValue)
            {
                queryable = queryable.Where(te => te.Appreciation == filter.Appreciation.Value);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            if (totalCount == 0) return new PagedResultDto<TravelExperienceDTO>(0, new List<TravelExperienceDTO>());

            var currentUserId = _currentUser.Id;
            var userCount = currentUserId.HasValue
                ? await AsyncExecuter.CountAsync(queryable.Where(te => te.UserId == currentUserId.Value))
                : 0;

            List<TravelExperience> experiences;
            if (userCount == 0)
            {
                queryable = ApplySorting(queryable, filter.PagingAndSorting);
                queryable = ApplyPaging(queryable, filter.PagingAndSorting);
                experiences = await AsyncExecuter.ToListAsync(queryable);
            }
            else
            {
                var skipCount = filter.PagingAndSorting.SkipCount;
                var maxResultCount = filter.PagingAndSorting.MaxResultCount;

                var userQuery = ApplySorting(
                    queryable.Where(te => te.UserId == currentUserId!.Value),
                    filter.PagingAndSorting
                );
                var othersQuery = ApplySorting(
                    queryable.Where(te => te.UserId != currentUserId!.Value),
                    filter.PagingAndSorting
                );

                if (skipCount < userCount)
                {
                    experiences = await AsyncExecuter.ToListAsync(
                        userQuery.Skip(skipCount).Take(maxResultCount)
                    );

                    var remaining = maxResultCount - experiences.Count;
                    if (remaining > 0)
                    {
                        var otherItems = await AsyncExecuter.ToListAsync(othersQuery.Take(remaining));
                        experiences.AddRange(otherItems);
                    }
                }
                else
                {
                    experiences = await AsyncExecuter.ToListAsync(
                        othersQuery.Skip(skipCount - userCount).Take(maxResultCount)
                    );
                }
            }

            return await BuildTravelExperienceDtoListAsync(experiences, totalCount);
        }
        public async Task<PagedResultDto<TravelExperienceDTO>> FilterTravelExperiencesForUser(FilterTravelExperiencesByUserRequestDTO filter)
        {
            var queryable = await _repository.GetQueryableAsync();
            queryable = queryable.Where(te => te.UserId == filter.UserId);

            if (filter.Appreciation.HasValue)
            {
                queryable = queryable.Where(te => te.Appreciation == filter.Appreciation.Value);
            }

            if (!filter.KeyWord.IsNullOrWhiteSpace())
            {
                var keyWords = await _keyWordRepository.GetListAsync(k => k.Word.Contains(filter.KeyWord));
                var experienceIds = keyWords.Select(k => k.TravelExperienceId)
                                            .Distinct()
                                            .ToList();
                queryable = queryable.Where(te => experienceIds.Contains(te.Id));
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            queryable = ApplySorting(queryable, filter.PagingAndSorting);
            queryable = ApplyPaging(queryable, filter.PagingAndSorting);

            var experiences = await AsyncExecuter.ToListAsync(queryable);

            return await BuildTravelExperienceDtoListAsync(experiences, totalCount);
        }
        public async Task<TravelExperienceAppreciationsDto> GetTravelExperienceAppreciations(Guid destinationId)
        {
            var queryable = await _repository.GetQueryableAsync();
            var groupedByQueryable = queryable.Where(te => te.DestinationId == destinationId)
                                              .GroupBy(te => te.Appreciation)
                                              .Select(g => new { Appreciation = g.Key, Count = g.Count() });

            var appreciationResponse = groupedByQueryable.ToDictionary(ac => ac.Appreciation, ac => ac.Count);

            return new TravelExperienceAppreciationsDto
            {
                Positive = appreciationResponse.TryGetValue(Appreciation.Positive, out var pos) ? pos : 0,
                Neutral = appreciationResponse.TryGetValue(Appreciation.Neutral, out var neu) ? neu : 0,
                Negative = appreciationResponse.TryGetValue(Appreciation.Negative, out var neg) ? neg : 0
            };
        }

        [RemoteService(false)]
        public async Task UploadImagesAsync(Guid travelExperienceId, List<ImageUploadInput> images)
        {
            var experience = await _repository.GetAsync(travelExperienceId);

            EnsureOwner(experience);

            await UploadImagesInternalAsync(experience, images);
        }

        [AllowAnonymous]
        [RemoteService(false)]
        public async Task<TravelExperienceImageResult> GetImageInternalAsync(Guid travelExperienceId, Guid imageId)
        {
            var image = await _imageRepository.GetAsync(imageId);

            if (image == null || image.TravelExperienceId != travelExperienceId)
            {
                throw new EntityNotFoundException(ErrorNames.TravelExperienceImageNotFound);
            }

            var blobName = image.ImageUrl;

            if (string.IsNullOrWhiteSpace(blobName))
            {
                throw new EntityNotFoundException(ErrorNames.TravelExperienceImageNotFound);
            }

            var content = await _blobContainer.GetAllBytesAsync(blobName);

            return new TravelExperienceImageResult
            {
                Content = content,
                ContentType = GetContentType(blobName)
            };
        }
        private async Task UploadImagesInternalAsync(TravelExperience experience, List<ImageUploadInput> images, bool saveToRepository = true)
        {
            if (images == null || images.Count == 0) return;

            var validImages = images.Where(i => i != null && i.Content != null && i.Content.Length > 0)
                                    .ToList();

            if (validImages.Count == 0) return;

            var currentImages = await _imageRepository.GetListAsync(i => i.TravelExperienceId == experience.Id);

            if (currentImages.Count + validImages.Count > 5)
            {
                throw new BusinessException(ErrorNames.MaxImagesExceededCode)
                            .WithData("message", ErrorNames.MaxImagesExceeded);
            }

            foreach (var image in validImages)
            {
                var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

                EnsureImageFormatIsValid(extension);

                var imageId = _guidGenerator.Create();
                var blobName = $"{experience.Id}_{imageId}{extension}";

                await _blobContainer.SaveAsync(blobName, image.Content, overrideExisting: false);

                experience.AddImage(imageId, blobName);
            }

            if (saveToRepository)
            {
                await _repository.UpdateAsync(experience, autoSave: true);
            }
        }
        private async Task<TravelExperienceDTO> BuildTravelExperienceDtoAsync(TravelExperience experience)
        {
            var result = await BuildTravelExperienceDtoListAsync(new List<TravelExperience> { experience }, 1);

            return result.Items.First();
        }
        private async Task<PagedResultDto<TravelExperienceDTO>> BuildTravelExperienceDtoListAsync(List<TravelExperience> experiences, long totalCount)
        {
            if (experiences.Count == 0) return new PagedResultDto<TravelExperienceDTO>();

            var experienceIds = experiences.Select(e => e.Id)
                                           .ToList();

            var images = await _imageRepository.GetListAsync(i => experienceIds.Contains(i.TravelExperienceId));

            var keyWords = await _keyWordRepository.GetListAsync(k => experienceIds.Contains(k.TravelExperienceId));

            var result = experiences.Select(te => new TravelExperienceDTO
            {
                Id = te.Id,
                UserId = te.UserId,
                DestinationId = te.DestinationId,
                Comment = te.Comment,
                Appreciation = (int)te.Appreciation,
                CreationTime = te.CreationTime,
                LastModificationTime = te.LastModificationTime,
                Images = images.Where(i => i.TravelExperienceId == te.Id)
                               .Select(i => new TravelExperienceImageDTO
                               {
                                   Id = i.Id,
                                   ImageUrl = BuildImageUrl(te.Id, i.Id)
                               }
                        ).ToList(),
                KeyWords = keyWords.Where(k => k.TravelExperienceId == te.Id)
                                   .Select(k => new KeyWordDTO
                                   {
                                       Id = k.Id,
                                       word = k.Word
                                   }
                        ).ToList()
            }
            ).ToList();

            return new PagedResultDto<TravelExperienceDTO>(totalCount, result);
        }
        private void EnsureOwner(TravelExperience experience)
        {
            if (experience.UserId != _currentUser.GetId())
            {
                throw new AbpAuthorizationException(ErrorNames.UserIsNotOwner);
            }
        }
        private static void ValidateExperienceData(CreateUpdateTravelExperienceDTO dto)
        {
            var hasComment = !string.IsNullOrWhiteSpace(dto.Comment);

            var hasKeyWords = dto.KeyWords != null && dto.KeyWords.Any(k => !string.IsNullOrWhiteSpace(k));

            if (!hasComment && !hasKeyWords)
            {
                throw new BusinessException(ErrorNames.TravelExperienceMissedInformationCode)
                             .WithData("message", ErrorNames.TravelExperienceMissedInformation);
            }

            var imagesCount = dto.Images?.Count ?? 0;

            if (imagesCount > SettingKeys.MaxImagesPerTravelExperience)
            {
                throw new BusinessException(ErrorNames.MaxImagesExceededCode)
                              .WithData("message", ErrorNames.MaxImagesExceeded);
            }

            var keyWordsCount = dto.KeyWords?.Count(k => !string.IsNullOrWhiteSpace(k)) ?? 0;

            if (keyWordsCount > SettingKeys.MaxKeywordsPerTravelExperience)
            {
                throw new BusinessException(ErrorNames.MaxKeywordsExceededCode)
                              .WithData("message", ErrorNames.MaxImagesExceeded);
            }
        }
        private static string BuildImageUrl(Guid travelExperienceId, Guid imageId)
        {
            return $"/api/travel-experience/{travelExperienceId}/images/{imageId}";
        }
        private static string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
        }
        private void EnsureImageFormatIsValid(string extension)
        {
            if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
            {
                throw new BusinessException(ErrorNames.FormatNotValidCode)
                            .WithData("message", ErrorNames.FormatNotValid);
            }
        }
    }
}