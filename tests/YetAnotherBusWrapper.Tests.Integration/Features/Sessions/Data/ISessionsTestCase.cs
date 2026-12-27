using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sessions.Data;

public interface ISessionsTestCase
{
    int TestCaseId { get; }
    ConsumerEntityKind EntityKind { get; }
    string EntityLogicalName { get; }
    string? SubscriptionName { get; }
    IReadOnlyList<ExistingQueue> ExistingQueues { get; }
    bool TopicExistsBeforeStart { get; }
    IReadOnlyList<ExistingSubscription> ExistingSubscriptions { get; }
    bool CreateOnStartup { get; }
    bool FailStartupOnProvisioningError { get; }
    bool SessionsEnabled { get; }
    int MaxConcurrentSessions { get; }
    TimeSpan? SessionIdleTimeout { get; }
    HoldPlan HoldPlan { get; }
    IReadOnlyList<OrderPlaced> Messages { get; }
    void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message);
}
