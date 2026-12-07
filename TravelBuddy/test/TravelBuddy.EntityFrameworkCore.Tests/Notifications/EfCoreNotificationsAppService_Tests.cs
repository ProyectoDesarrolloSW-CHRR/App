using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelBuddy.EntityFrameworkCore;
using Xunit;

namespace TravelBuddy.Notifications
{
    [Collection(TravelBuddyTestConsts.CollectionDefinitionName)]
    public class EfCoreNotificationsAppService_Tests : NotificationsAppService_Tests<TravelBuddyEntityFrameworkCoreTestModule>
    {
    }
}
