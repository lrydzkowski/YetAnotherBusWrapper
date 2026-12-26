using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data;

public interface IBestEffortSendingTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    string TopicNamespaceName { get; }
    bool QueueExistsBeforeStart { get; }
    bool QueueRequiresSession { get; }
    bool TopicExistsBeforeStart { get; }
    bool CancelSend { get; }
    SendOptions? QueueSendOptions { get; }
    IReadOnlyList<ReportGenerated> QueueMessages { get; }
    IReadOnlyList<OrderPlaced> TopicMessages { get; }
    void ConfigureQueueNamespace(NamespaceOptions options);
    void ConfigureTopicNamespace(NamespaceOptions options);
    void ConfigureQueue(QueueOptions options);
    void ConfigureQueueMessage(ServiceBusMessage serviceBusMessage, ReportGenerated message);
    void ConfigureTopic(TopicOptions options);
}
