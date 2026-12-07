using TravelBuddy.EntityFrameworkCore;
using Xunit;

namespace TravelBuddy.Workers;

[Collection(TravelBuddyTestConsts.CollectionDefinitionName)]
public class EfCoreEventSyncWorker_Tests : EventSyncWorker_Tests<TravelBuddyEntityFrameworkCoreTestModule>
{
}
