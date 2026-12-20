using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data;

public interface IClientSharingTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    IReadOnlyList<string> SubscriptionNames { get; }
    ReportGenerated? QueueMessage { get; }
    OrderPlaced? TopicMessage { get; }
    void Configure(YetAnotherBusWrapperBuilder builder);
    void ConfigureQueue(QueueOptions options);
    void ConfigureTopic(TopicOptions options);
    void ConfigureSubscription(string subscriptionName, SubscriptionOptions options);
}
