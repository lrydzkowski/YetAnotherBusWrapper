using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends three reports to a best-effort queue with SkipOversizedMessages on, where the second report is larger than the
// 256 KB batch limit.
// Expect: SendAsync returns PartiallySent with two message IDs and oversized index 1, the first and third reports reach
// the queue, and an Error log names the skipped message.
internal class T08SkipOversizedMessage : IBestEffortSendingTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => new() { SkipOversizedMessages = true };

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
