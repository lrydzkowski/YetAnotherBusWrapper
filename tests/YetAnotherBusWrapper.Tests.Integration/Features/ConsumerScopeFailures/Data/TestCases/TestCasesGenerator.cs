namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IConsumerScopeFailuresTestCase> Generate()
    {
        yield return new T01DisposalAlwaysFails();
        yield return new T02DisposalFailsOnce();
        yield return new T03ConsumerAndDisposalFail();
        yield return new T04DisposalFailsAfterDeadLettering();
        yield return new T05DependencyCreationFails();
    }
}
