using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data;

public interface INamespaceClientSharingTestCase
{
    int TestCaseId { get; }
    string QueueNamespaceName { get; }
    string TopicNamespaceName { get; }
    IReadOnlyList<string> SubscriptionNames { get; }
    ReportGenerated? QueueMessage { get; }
    OrderPlaced? TopicMessage { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
