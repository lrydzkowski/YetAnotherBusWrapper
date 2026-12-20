using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables only the billing subscription, then sends one report to the queue and one order to the topic.
// Expect: The queue, the topic and only the shipping subscription are provisioned, the billing consumer isn't started,
// both sends succeed, and the order is delivered to shipping but not to billing.
internal class T03DisabledSubscription : IDisabledEntitiesTestCase
{
    public int TestCaseId => 3;

    public int ExpectedQueueDeliveries => 1;

    public int ExpectedBillingDeliveries => 0;

    public int ExpectedShippingDeliveries => 1;

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        if (subscriptionLogicalName != DisabledEntitiesTests.BillingSubscriptionLogicalName)
        {
            return;
        }

        options.Enabled = false;
        options.SubscriptionName = null;
    }
}
