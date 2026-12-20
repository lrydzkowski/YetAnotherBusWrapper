using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Runs the health checks with the Peek check kind on the queue and subscriptions when no entity exists.
// Expect: The overall status is Unhealthy, the queue and subscription entries fail with ServiceBusException
// (MessagingEntityNotFound), and the topic entry reports that the topic doesn't exist.
internal class T04MissingEntitiesWithPeekCheck : IHealthChecksTestCase
{
    public int TestCaseId => 4;

    public bool EntitiesExist => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }
}
