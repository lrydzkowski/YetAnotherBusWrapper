using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates all entities beforehand, disables only the billing subscription and runs the health checks.
// Expect: The overall status is Degraded, the billing entry is Degraded as disabled, and the queue, topic and shipping
// entries are Healthy.
internal class T06DisabledSubscription : IHealthChecksTestCase
{
    public int TestCaseId => 6;

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        if (subscriptionLogicalName != HealthChecksTests.BillingSubscriptionLogicalName)
        {
            return;
        }

        options.Enabled = false;
    }
}
