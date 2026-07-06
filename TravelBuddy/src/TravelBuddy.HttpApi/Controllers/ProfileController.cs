using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Profiles;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace TravelBuddy.Controllers
{
    [Authorize]
    [RemoteService(false)]
    [Route("api/profile")]
    public class ProfileController : AbpController
    {
        private readonly IProfileAppService _profileAppService;

        public ProfileController(IProfileAppService profileAppService)
        {
            _profileAppService = profileAppService;
        }


        [HttpPost("upload-photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is required");
            }

            byte[] content;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                content = ms.ToArray();
            }

            await _profileAppService.UploadProfilePhotoAsync(
                content,
                file.FileName,
                file.ContentType
            );

            return NoContent();
        }

        [HttpPost("upload-photo/{userId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPhotoForUser(IFormFile file, Guid userId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is required");
            }

            byte[] content;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                content = ms.ToArray();
            }

            await _profileAppService.UploadPhotoForUserAsync(
                userId,
                content,
                file.FileName,
                file.ContentType
            );

            return NoContent();
        }
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO input)
        {
            await _profileAppService.ChangePasswordAsync(input);
            return NoContent();
        }

        [HttpDelete("account")]
        public async Task<IActionResult> DeleteAccount()
        {
            await _profileAppService.DeleteAccountAsync();
            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("photo/{userId}")]
        public async Task<IActionResult> GetProfilePhoto(Guid userId)
        {
            var result = await _profileAppService.GetProfilePhotoInternalAsync(userId);

            Response.Headers["Cache-Control"] = "no-store, no-cache";

            return File(result.Content, result.ContentType);
        }
    }
}
