namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IShutdownTestCase> Generate()
    {
        yield return new T01StopTimeoutElapsedWhileConsumerIsBusy();
        yield return new T02ConsumerCancelledOnStop();
        yield return new T03StopTimeoutElapsedBeforeStop();
        yield return new T04ConsumerStopTimeoutElapsed();
        yield return new T05EntityDeletionTimeoutElapsed();
    }
}
