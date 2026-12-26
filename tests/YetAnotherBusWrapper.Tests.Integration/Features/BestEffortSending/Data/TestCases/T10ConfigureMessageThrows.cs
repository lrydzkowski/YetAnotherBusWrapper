using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends two reports to an enabled best-effort queue whose ConfigureMessage action throws for the second report.
// Expect: SendAsync returns Failed with no message IDs, one Error log says that 0 of 2 messages were sent, and the
// queue stays empty.
internal class T10ConfigureMessageThrows : IBestEffortSendingTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => null;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1"), new(2, "report-2")];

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
        if (message == QueueMessages[1])
        {
            throw new InvalidOperationException("Message configuration failed.");
        }
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.BestEffort = true;
    }
}
