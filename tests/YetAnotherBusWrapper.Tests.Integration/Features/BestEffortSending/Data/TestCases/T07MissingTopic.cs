using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one order to an enabled best-effort topic that does not exist in the emulator.
// Expect: SendAsync returns Failed with no message IDs instead of throwing, and an Error log says 0 of 1 messages were
// sent to topic 'orders'.
internal class T07MissingTopic : IBestEffortSendingTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => null;

    public IReadOnlyList<ReportGenerated> QueueMessages => [];

    public IReadOnlyList<OrderPlaced> TopicMessages => [new("order-001", 2, OrderStatus.New)];

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
    }

    public void ConfigureQueueMessage(ServiceBusMessage serviceBusMessage, ReportGenerated message)
    {
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.BestEffort = true;
    }
}
