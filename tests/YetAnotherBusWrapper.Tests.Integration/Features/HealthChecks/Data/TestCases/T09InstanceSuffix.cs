using NSubstitute;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Enables UseInstanceSuffix on the queue, the topic and the billing subscription with instance name instance-01, and
// runs the health checks when no entity exists.
// Expect: The overall status is Unhealthy and each entry reports that its entity doesn't exist, with the queue, topic
// and billing subscription names ending in -instance-01 and the shipping subscription name unchanged under the suffixed
// topic.
internal class T09InstanceSuffix : IHealthChecksTestCase
{
    private const string InstanceName = "instance-01";

    public int TestCaseId => 9;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public bool RegistersBus => true;

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        IInstanceNameProvider instanceNameProvider = Substitute.For<IInstanceNameProvider>();
        instanceNameProvider.GetInstanceName().Returns(InstanceName);
        builder.UseInstanceNameProvider(instanceNameProvider);
    }

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.UseInstanceSuffix = true;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.UseInstanceSuffix = true;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.UseInstanceSuffix = subscriptionName == BillingSubscriptionName;
    }
}
