using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one report to a best-effort queue that does not exist in the emulator.
// Expect: SendAsync returns Failed with no message IDs instead of throwing, and an Error log says 0 of 1 messages were
// sent to queue 'reports'.
internal class T04MissingQueue : IBestEffortSendingTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => false;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => null;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1")];

    public IReadOnlyList<OrderPlaced> TopicMessages => [];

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
