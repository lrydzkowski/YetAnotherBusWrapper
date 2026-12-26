using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends three reports to a best-effort queue where the second report is larger than the 256 KB batch limit.
// Expect: SendAsync returns Failed with the first message ID instead of throwing, only the first report reaches the
// queue, and an Error log says 1 of 3 messages were sent.
internal class T05OversizedMessageAfterFirstBatch : IBestEffortSendingTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => null;

    public IReadOnlyList<ReportGenerated> QueueMessages =>
    [
        new(1, "report-1"),
        new(2, new string('x', 300 * 1024)),
        new(3, "report-3")
    ];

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
