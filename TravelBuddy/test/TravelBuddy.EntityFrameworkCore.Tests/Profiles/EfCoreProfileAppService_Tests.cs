using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.Destinations;
using TravelBuddy.EntityFrameworkCore;
using Xunit;

namespace TravelBuddy.Profiles
{
    [Collection(TravelBuddyTestConsts.CollectionDefinitionName)]
    public class EfCoreProfileAppService_Tests : ProfileAppService_Tests<TravelBuddyEntityFrameworkCoreTestModule>
    {
    }
}
