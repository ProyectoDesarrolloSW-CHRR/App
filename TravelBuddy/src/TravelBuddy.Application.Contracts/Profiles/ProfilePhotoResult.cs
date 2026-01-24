using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Profiles
{
    public class ProfilePhotoResult
    {
        public byte[] Content { get; set; } = default!;
        public string ContentType { get; set; } = default!;
    }
}
