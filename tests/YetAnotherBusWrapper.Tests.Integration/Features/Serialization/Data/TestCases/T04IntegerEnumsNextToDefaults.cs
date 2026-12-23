using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one paid order on each of two queues. Queue 'orders' has its own JsonMessageSerializer without the
// string enum converter, and queue 'orders-copy' uses the defaults.
// Expect: the body in 'orders' has status 1, the body in 'orders-copy' has status "Paid", and both orders are delivered
// unchanged.
internal class T04IntegerEnumsNextToDefaults : IEntitySerializerTestCase
{
    public int TestCaseId => 4;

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
    }

    public void ConfigureQueue(string logicalEntityName, QueueOptions options)
    {
        if (logicalEntityName != "orders")
        {
            return;
        }

        JsonSerializerOptions jsonSerializerOptions = JsonMessageSerializer.CreateDefaultOptions();
        jsonSerializerOptions.Converters.Clear();
        options.MessageSerializer = new JsonMessageSerializer(jsonSerializerOptions);
    }

    public void ConfigureTopic(string logicalEntityName, TopicOptions options)
    {
    }
}
