using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one order after UseMessageSerializer selects JsonMessageSerializer. The host registers its own
// kebab-case JsonSerializerOptions, and ConfigureJsonSerializerOptions sets the snake_case_lower naming policy.
// Expect: the body uses snake_case property names with the status as a string, so the registered options are ignored,
// and the order is delivered unchanged.
internal class T09UseMessageSerializerSelectsJson : IEntitySerializerTestCase
{
    public int TestCaseId => 9;

    public IReadOnlyList<string> QueueLogicalNames => ["orders"];

    public IReadOnlyList<string> TopicLogicalNames => [];

    public string SubscriptionName => "billing";

    public IReadOnlyList<EntityMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.Paid))
    ];

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower
            }
        );
    }

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.UseMessageSerializer<JsonMessageSerializer>();
        builder.ConfigureJsonSerializerOptions(
            options => options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );
    }

    public void ConfigureQueue(string logicalEntityName, QueueOptions options)
    {
    }

    public void ConfigureTopic(string logicalEntityName, TopicOptions options)
    {
    }
}
