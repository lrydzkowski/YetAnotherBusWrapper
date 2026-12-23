using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one order on each of two queues after ConfigureJsonSerializerOptions sets the snake_case_lower
// naming policy. Queue 'orders' has its own JsonMessageSerializer with the default options.
// Expect: the body in 'orders' uses camelCase property names, the body in 'orders-copy' uses snake_case ones, and both
// orders are delivered unchanged.
internal class T05OwnSerializerIgnoresJsonSerializerOptions : IEntitySerializerTestCase
{
    public int TestCaseId => 5;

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
        builder.ConfigureJsonSerializerOptions(
            options => options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );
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
