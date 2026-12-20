using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates a session-enabled queue and session-enabled subscriptions beforehand and runs the health checks with the Peek
// check kind on the queue and subscriptions.
// Expect: The overall status is Healthy and each of the four entries reports that its entity exists.
internal class T07SessionEntitiesWithPeekCheck : IHealthChecksTestCase
{
    public int TestCaseId => 7;

    public bool EntitiesRequireSession => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }
}
