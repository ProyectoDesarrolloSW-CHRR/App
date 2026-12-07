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
        Task<PublicProfileDTO> CreateAsync(CreateProfileDTO input);
        Task<PublicProfileDTO> GetProfileAsync(Guid id);
        Task<PublicProfileDTO> GetProfileInternalAsync(Guid id);
        Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName);
        Task<PublicProfileDTO> UpdateAsync(UpdateProfileDTO input);
        Task<PagedResultDto<PublicProfileDTO>> GetProfilesByUsernameAsync(SearchProfileDTO searchProfileDTO);
        Task<PublicProfileDTO> AdminUpdateUserAsync(Guid userId, AdminUpdateProfileDTO input);
        Task ChangePasswordAsync(ChangePasswordDTO input);
        Task DeleteAccountAsync();
        Task UploadProfilePhotoAsync(byte[] content, string fileName, string contentType);
        Task<ProfilePhotoResult> GetProfilePhotoInternalAsync(Guid userId);
    }
}
