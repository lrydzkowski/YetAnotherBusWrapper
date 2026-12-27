using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data;

public interface ITransportTypeTestCase
{
    int TestCaseId { get; }
    string LogicalName { get; }
    string SubscriptionName { get; }
    ConsumerEntityKind EntityKind { get; }
    OrderPlaced? SentMessage { get; }
    string? ExistingMessageBody { get; }
    void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, string webSocketConnectionString);
}
