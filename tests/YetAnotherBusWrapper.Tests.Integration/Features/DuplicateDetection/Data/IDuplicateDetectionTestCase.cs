using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data;

public interface IDuplicateDetectionTestCase
{
    int TestCaseId { get; }
    ConsumerEntityKind EntityKind { get; }
    string EntityLogicalName { get; }
    string? SubscriptionName { get; }
    bool CreateOnStartup { get; }
    bool FailStartupOnProvisioningError { get; }
    TimeSpan DuplicateDetectionWindow { get; }
    IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls { get; }

    void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message);
}
