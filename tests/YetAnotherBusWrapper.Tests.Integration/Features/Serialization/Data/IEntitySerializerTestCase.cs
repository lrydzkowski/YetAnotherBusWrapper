using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;

public interface IEntitySerializerTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> QueueLogicalNames { get; }
    IReadOnlyList<string> TopicLogicalNames { get; }
    string SubscriptionName { get; }
    IReadOnlyList<EntityMessage> Messages { get; }
    void ConfigureServices(IServiceCollection services);
    void ConfigureBus(YetAnotherBusWrapperBuilder builder);
    void ConfigureQueue(string logicalEntityName, QueueOptions options);
    void ConfigureTopic(string logicalEntityName, TopicOptions options);
}
