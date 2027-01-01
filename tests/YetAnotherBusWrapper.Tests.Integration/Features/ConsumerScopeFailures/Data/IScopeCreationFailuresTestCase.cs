using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public interface IScopeCreationFailuresTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    int MaxDeliveryCount { get; }
    string MessageId { get; }
    OrderPlaced Message { get; }
    int DeadLetteredMessagesToWaitFor { get; }
}
