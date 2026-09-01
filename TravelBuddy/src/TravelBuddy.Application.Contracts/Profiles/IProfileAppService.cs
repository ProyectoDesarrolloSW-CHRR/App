using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TravelBuddy.Profiles
{
    public interface IProfileAppService
    {
        public Task<PublicProfileDTO> CreateAsync(CreateProfileDTO input);
        public Task<PublicProfileDTO> GetProfileAsync(Guid id);
        public Task<PublicProfileDTO> GetProfileInternalAsync(Guid id);

        public Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName);

        public Task<PublicProfileDTO> UpdateAsync(UpdateProfileDTO input);
        public Task<PagedResultDto<PublicProfileDTO>> GetProfilesByUsernameAsync(SearchProfileDTO searchProfileDTO);

        public Task<PublicProfileDTO> AdminUpdateUserAsync(
            Guid userId,
            AdminUpdateProfileDTO input);
        public Task UpdatePreferences(bool notificationsEnabled, bool byMail, bool byScreen, bool weekly);

        public Task ChangePasswordAsync(ChangePasswordDTO input);

        public Task DeleteAccountAsync();

        public Task UploadProfilePhotoAsync(byte[] content, string fileName, string contentType);

        public Task UploadPhotoForUserAsync(
            Guid userId,
            byte[] content,
            string fileName,
            string contentType);

        public Task<ProfilePhotoResult> GetProfilePhotoInternalAsync(Guid userId);
    }
}
