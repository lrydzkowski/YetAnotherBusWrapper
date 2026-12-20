namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue, a topic and ten subscriptions on the same connection string with default client retry options,
// then sends one report and one order.
// Expect: the host starts, both sends return Sent, the queue consumer gets one delivery and the ten subscriptions get
// ten deliveries, and the queue, topic and subscriptions are created.
internal class T01DefaultRetryOptionsWithManyRegistrations : IClientSharingTestCase
{
    public int TestCaseId => 1;

    public int SubscriptionCount => 10;
}
