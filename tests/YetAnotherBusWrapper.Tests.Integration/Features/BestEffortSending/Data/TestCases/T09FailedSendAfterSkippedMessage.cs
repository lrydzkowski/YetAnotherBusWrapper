using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends two reports without a session ID to a best-effort queue that requires sessions, with SkipOversizedMessages on.
// The first report is larger than the 256 KB batch limit, and Service Bus rejects the second one.
// Expect: SendAsync returns Failed with no message IDs and oversized index 0, the queue stays empty, and Error logs
// name the skipped message and the failed send.
internal class T09FailedSendAfterSkippedMessage : IBestEffortSendingTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => true;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> QueueMessages =>
    [
        new(1, new string('x', 300 * 1024)),
        new(2, "report-2")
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
