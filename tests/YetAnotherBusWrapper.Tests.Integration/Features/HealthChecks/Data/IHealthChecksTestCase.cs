using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data;

public interface IHealthChecksTestCase
{
    int TestCaseId { get; }
    bool EntitiesExist => true;
    bool EntitiesRequireSession => false;
    bool RegistersBus => true;

    void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    void ConfigureQueue(QueueOptions options)
    {
    }

    void ConfigureTopic(TopicOptions options)
    {
    }

    void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
    }
}
