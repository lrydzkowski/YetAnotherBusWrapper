using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data;

public interface ILifecycleTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    bool QueueExistsBeforeStart { get; }

    void ConfigureQueue(QueueOptions options);

    void Configure(YetAnotherBusWrapperBuilder builder);

    Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken);
}
