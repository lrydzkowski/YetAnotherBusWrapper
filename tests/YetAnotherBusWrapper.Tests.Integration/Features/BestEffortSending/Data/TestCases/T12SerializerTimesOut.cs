using Azure.Messaging.ServiceBus;
using NSubstitute;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends two reports to an enabled best-effort queue whose serializer throws an OperationCanceledException. The caller
// doesn't cancel the send.
// Expect: SendAsync returns Failed with no message IDs, one Error log says that 0 of 2 messages were sent, and the
// queue stays empty.
internal class T12SerializerTimesOut : IBestEffortSendingTestCase
{
    public int TestCaseId => 12;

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
        IMessageSerializer serializer = Substitute.For<IMessageSerializer>();
        serializer.Serialize(Arg.Any<ReportGenerated>())
            .Returns(_ => throw new OperationCanceledException("Serialization timed out."));
        options.BestEffort = true;
        options.MessageSerializer = serializer;
    }

    public void ConfigureQueueMessage(ServiceBusMessage serviceBusMessage, ReportGenerated message)
    {
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.BestEffort = true;
    }
}
