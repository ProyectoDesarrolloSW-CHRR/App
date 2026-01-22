using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Profiles;

namespace TravelBuddy.Destinations
{
    public interface IProfileAppService
    {
        public Task<PublicProfileDTO> GetProfileAsync(Guid id);
        public Task<PublicProfileDTO> GetProfileByUserNameAsync(string userName);

        public Task<List<PublicProfileDTO>> GetProfilesByUsernameAsync(string partialUserName, int skipCount);
    }
}
