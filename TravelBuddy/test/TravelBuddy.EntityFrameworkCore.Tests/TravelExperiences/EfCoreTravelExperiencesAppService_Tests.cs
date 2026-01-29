using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.EntityFrameworkCore;
using Xunit;

namespace TravelBuddy.TravelExperiences
{
    [Collection(TravelBuddyTestConsts.CollectionDefinitionName)]
    public class EfCoreTravelExperiencesAppService_Tests : TravelExperiencesAppService_Tests<TravelBuddyEntityFrameworkCoreTestModule>
    {
    }
}
