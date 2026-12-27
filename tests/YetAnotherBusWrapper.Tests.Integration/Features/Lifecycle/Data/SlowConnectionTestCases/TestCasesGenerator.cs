namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.SlowConnectionTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ISlowConnectionTestCase> Generate()
    {
        yield return new T01QueueDeletedOnShutdown();
        yield return new T02SubscriptionDeletedOnShutdown();
    }
}
