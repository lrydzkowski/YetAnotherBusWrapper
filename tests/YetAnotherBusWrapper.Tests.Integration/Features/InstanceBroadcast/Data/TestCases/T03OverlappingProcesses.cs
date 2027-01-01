using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data.TestCases;

// Starts two hosts with the default instance name provider on the same machine, like two processes that overlap during a
// restart. Each creates its own subscription with AutoDeleteOnIdle on startup and deletes it on shutdown. Sends one
// order, stops the first host, and sends another order.
// Expect: the random instance suffixes differ, so each host has its own subscription and receives the first order,
// stopping the first host deletes only its subscription, and only the second host receives the second order.
internal class T03OverlappingProcesses : IInstanceBroadcastTestCase
{
    public int TestCaseId => 3;

    public string TopicLogicalName => "orders";

    public string SubscriptionLogicalName => "cache";

    public string? StoppedInstanceName => null;

    public string? RunningInstanceName => null;

    public OrderPlaced MessageSentToBothInstances => new("order-001", 1, OrderStatus.New);

    public OrderPlaced MessageSentAfterStop => new("order-002", 2, OrderStatus.Paid);

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
        options.AutoDeleteOnIdle = TimeSpan.FromHours(1);
    }
}
