using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public interface IConsumerScopeFailuresTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    int MaxDeliveryCount { get; }
    ConsumerFailurePlan FailurePlan { get; }
    OrderPlaced Message { get; }
    int DeliveriesToWaitFor { get; }
    int DeadLetteredMessagesToWaitFor { get; }
    void ConfigureServices(IServiceCollection services);
}
