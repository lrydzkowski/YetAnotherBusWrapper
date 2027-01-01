using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data.TestCases;

// Starts two hosts with instance names 'instance-01' and 'instance-02' that share a topic. Each creates its own
// subscription on startup and deletes it on shutdown. Sends one order, stops the first host, and sends another order.
// Expect: each host has its own subscription and receives the first order, stopping the first host deletes only its
// subscription, and only the second host receives the second order.
internal class T01TwoInstances : IInstanceBroadcastTestCase
{
    public int TestCaseId => 1;

    public string TopicLogicalName => "orders";

    public string SubscriptionLogicalName => "cache";

    public string? StoppedInstanceName => "instance-01";

    public string? RunningInstanceName => "instance-02";

    public OrderPlaced MessageSentToBothInstances => new("order-001", 1, OrderStatus.New);

    public OrderPlaced MessageSentAfterStop => new("order-002", 2, OrderStatus.Paid);

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
