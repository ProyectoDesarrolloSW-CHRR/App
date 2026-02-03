using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Profiles
{
    public interface IProfileAppService
    {
        public Task<PublicProfileDTO> GetProfileAsync(Guid id);
        public Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName);

        public Task<List<PublicProfileDTO>> GetProfilesByUsernameAsync(string partialUserName, int skipCount);

        public Task UpdatePreferences(bool byMail, bool byScreen, bool weekly);

        public Task UploadProfilePhotoAsync(byte[] content, string fileName, string contentType);

        public Task<ProfilePhotoResult> GetProfilePhotoInternalAsync(Guid userId);
    }
}
