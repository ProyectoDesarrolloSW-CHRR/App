using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TravelBuddy.Errors;
using TravelBuddy.TravelExperiences;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Domain.Entities;

namespace TravelBuddy.Controllers
{
    [Authorize]
    [RemoteService(false)]
    [Route("api/travel-experience")]
    public class TravelExperienceController : AbpController
    {
        private readonly ITravelExperienceService _travelExperienceService;

        public TravelExperienceController(
            ITravelExperienceService travelExperienceService)
        {
            _travelExperienceService = travelExperienceService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<TravelExperienceDTO> Create([FromForm] CreateUpdateTravelExperienceForm form)
        {
            var dto = new CreateUpdateTravelExperienceDTO
            {
                Comment = form.Comment,
                Appreciation = form.Appreciation,
                DestinationId = form.DestinationId,
                KeyWords = form.KeyWords ?? new List<string>(),
                Images = await ConvertFilesAsync(form.Files)
            };

            return await _travelExperienceService.CreateAsync(dto);
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<TravelExperienceDTO> Update(Guid id, [FromForm] CreateUpdateTravelExperienceForm form)
        {
            var dto = new CreateUpdateTravelExperienceDTO
            {
                Comment = form.Comment,
                Appreciation = form.Appreciation,
                DestinationId = form.DestinationId,
                KeyWords = form.KeyWords ?? new List<string>(),
                Images = await ConvertFilesAsync(form.Files),
                ExistingImageIds = form.ExistingImageIds
            };

            return await _travelExperienceService.UpdateAsync(id, dto);
        }

        [HttpPost("{travelExperienceId}/upload-images")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImages(Guid travelExperienceId, [FromForm] List<IFormFile> files)
        {
            if (files == null || files.Count == 0) return BadRequest(ErrorNames.TravelExperienceFilesRequired);

            var images = await ConvertFilesAsync(files);

            if (images.Count == 0) return BadRequest(ErrorNames.TravelExperienceInvalidFiles);

            await _travelExperienceService.UploadImagesAsync(travelExperienceId, images);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("{travelExperienceId}/images/{imageId}")]
        public async Task<IActionResult> GetImage(Guid travelExperienceId, Guid imageId)
        {
            try
            {
                var result = await _travelExperienceService.GetImageInternalAsync(travelExperienceId, imageId);

                Response.Headers["Cache-Control"] = "public,max-age=86400";

                return File(result.Content, result.ContentType);
            } catch (EntityNotFoundException)
            {
                return NotFound();
            }
        }

        private static async Task<List<ImageUploadInput>> ConvertFilesAsync(List<IFormFile>? files)
        {
            var images = new List<ImageUploadInput>();

            if (files == null || files.Count == 0) return images;

            foreach (var file in files)
            {
                if (file == null || file.Length == 0) continue;

                using var memoryStream = new MemoryStream();

                await file.CopyToAsync(memoryStream);

                images.Add(new ImageUploadInput
                {
                    Content = memoryStream.ToArray(),
                    FileName = file.FileName,
                    ContentType = file.ContentType
                });
            }

            return images;
        }
    }
}