using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends one order to a topic with its own snake_case_lower JsonMessageSerializer and consumes it from a subscription.
// The application-wide serializer keeps the defaults.
// Expect: the body uses snake_case property names, and the order is delivered unchanged because the subscription
// consumer uses the serializer of the topic.
internal class T07SubscriptionUsesTopicSerializer : IEntitySerializerTestCase
{
    public int TestCaseId => 7;

    public IReadOnlyList<string> QueueLogicalNames => [];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<EntityMessage> Messages =>
    [
        new("order-events", new OrderPlaced("order-001", 1, OrderStatus.Paid))
    ];

    public void ConfigureServices(IServiceCollection services)
    {
    }

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueue(string logicalEntityName, QueueOptions options)
    {
    }

    public void ConfigureTopic(string logicalEntityName, TopicOptions options)
    {
        JsonSerializerOptions jsonSerializerOptions = JsonMessageSerializer.CreateDefaultOptions();
        jsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.MessageSerializer = new JsonMessageSerializer(jsonSerializerOptions);
    }
}
