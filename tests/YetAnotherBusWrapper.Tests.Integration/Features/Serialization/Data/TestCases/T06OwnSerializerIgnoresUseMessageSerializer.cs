using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one order on each of two queues after UseMessageSerializer sets EnvelopeMessageSerializer. Queue
// 'orders' has its own JsonMessageSerializer with the default options.
// Expect: the message in 'orders' is plain application/json, the message in 'orders-copy' has an envelope body and
// content type, and both orders are delivered unchanged.
internal class T06OwnSerializerIgnoresUseMessageSerializer : IEntitySerializerTestCase
{
    public int TestCaseId => 6;

    public IReadOnlyList<string> QueueLogicalNames => ["orders", "orders-copy"];

    public IReadOnlyList<string> TopicLogicalNames => [];

    public string SubscriptionName => "billing";

    public IReadOnlyList<EntityMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.Paid)),
        new("orders-copy", new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public void ConfigureServices(IServiceCollection services)
    {
    }

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.UseMessageSerializer<EnvelopeMessageSerializer>();
    }

    public void ConfigureQueue(string logicalEntityName, QueueOptions options)
    {
        if (logicalEntityName == "orders")
        {
            options.MessageSerializer = new JsonMessageSerializer(JsonMessageSerializer.CreateDefaultOptions());
        }
    }

    public void ConfigureTopic(string logicalEntityName, TopicOptions options)
    {
    }
}
