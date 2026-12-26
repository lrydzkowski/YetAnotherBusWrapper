namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ILifecycleTestCase> Generate()
    {
        yield return new T01StartedAndStoppedOnce();
        yield return new T02StartedAndStoppedTwice();
        yield return new T03StartedConcurrently();
        yield return new T04RestartedAfterStop();
        yield return new T05DisposedWithoutStop();
        yield return new T06HostedServicesDisabled();
        yield return new T07ServicesDisposedSynchronously();
        yield return new T08StartupRollbackFails();
        yield return new T09TwoConsumersFailToStop();
        yield return new T10ConsumerStopCancelled();
        yield return new T11HostedServicesDisposedTwice();
        yield return new T12FailedStartupStopsStartedConsumers();
        yield return new T13StartedAgainAfterFailedStartup();
        yield return new T14StartedAfterDispose();
    }
}
