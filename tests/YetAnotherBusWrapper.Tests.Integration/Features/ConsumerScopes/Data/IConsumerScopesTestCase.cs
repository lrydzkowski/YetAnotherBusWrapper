using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public interface IConsumerScopesTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    int MaxDeliveryCount { get; }
    IReadOnlyList<OrderPlaced> Messages { get; }
    int ConsumedMessagesToWaitFor { get; }
    int DeadLetteredMessagesToWaitFor { get; }
    void ConfigureServices(IServiceCollection services);
}
