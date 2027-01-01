using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data.TestCases;

// Starts two hosts that share a topic and whose 64-character instance names differ only in the last character, so the
// full subscription names don't fit into 50 characters. Sends one order, stops the first host, and sends another order.
// Expect: the hashed instance suffixes differ, so each host has its own subscription and receives the first order,
// stopping the first host deletes only its subscription, and only the second host receives the second order.
internal class T02LongInstanceNames : IInstanceBroadcastTestCase
{
    public int TestCaseId => 2;

    public string TopicLogicalName => "orders";

    public string SubscriptionLogicalName => "cache";

    public string? StoppedInstanceName => "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcde0";

    public string? RunningInstanceName => "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcde1";

    public OrderPlaced MessageSentToBothInstances => new("order-001", 1, OrderStatus.New);

    public OrderPlaced MessageSentAfterStop => new("order-002", 2, OrderStatus.Paid);

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
