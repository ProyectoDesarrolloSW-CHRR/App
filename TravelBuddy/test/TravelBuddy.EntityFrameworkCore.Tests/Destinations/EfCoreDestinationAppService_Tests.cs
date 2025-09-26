using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy;
using TravelBuddy.EntityFrameworkCore;
using Xunit;

namespace TravelBuddy.Destinations
{
    [Collection(TravelBuddyTestConsts.CollectionDefinitionName)]
    public class EfCoreDestinationAppService_Tests : DestinationsAppService_Tests<TravelBuddyEntityFrameworkCoreTestModule>
    {

    }
}
