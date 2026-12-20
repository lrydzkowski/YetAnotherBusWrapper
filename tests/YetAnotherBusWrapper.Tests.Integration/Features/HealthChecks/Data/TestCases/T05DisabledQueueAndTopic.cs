using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Disables the queue and the topic (empty connection strings) and runs the health checks without creating any entity.
// Expect: The overall status is Degraded and all four entries are Degraded, reporting the queue, the topic and both of
// its subscriptions as disabled.
internal class T05DisabledQueueAndTopic : IHealthChecksTestCase
{
    public int TestCaseId => 5;

    public bool EntitiesExist => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.Enabled = false;
        options.ConnectionString = "";
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.Enabled = false;
        options.ConnectionString = "";
    }
}
