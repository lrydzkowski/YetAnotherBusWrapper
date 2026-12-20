using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand and runs the health checks with the Peek check kind on the
// queue and subscriptions.
// Expect: The overall status is Healthy and each of the four entries reports that its entity exists.
internal class T02ExistingEntitiesWithPeekCheck : IHealthChecksTestCase
{
    public int TestCaseId => 2;

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }
}
