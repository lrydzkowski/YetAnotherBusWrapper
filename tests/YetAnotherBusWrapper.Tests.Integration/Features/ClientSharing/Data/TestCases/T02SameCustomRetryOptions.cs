using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with one subscription on the same connection string, both with the same custom client
// retry options, then sends one report and one order.
// Expect: the host starts with the custom retry options on both registrations, both sends return Sent, and the queue
// and the subscription each get one delivery.
internal class T02SameCustomRetryOptions : IClientSharingTestCase
{
    public int TestCaseId => 2;

    public int SubscriptionCount => 1;

    public void ConfigureQueue(QueueOptions options)
    {
        options.ClientRetry.MaxRetries = 4;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(20);
        options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(5);
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ClientRetry.MaxRetries = 4;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(20);
        options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(5);
    }
}
