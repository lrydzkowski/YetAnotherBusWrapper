using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data;

public interface IInstanceBroadcastTestCase
{
    int TestCaseId { get; }
    string TopicLogicalName { get; }
    string SubscriptionLogicalName { get; }
    string? StoppedInstanceName { get; }
    string? RunningInstanceName { get; }
    OrderPlaced MessageSentToBothInstances { get; }
    OrderPlaced MessageSentAfterStop { get; }
    void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options);
}
