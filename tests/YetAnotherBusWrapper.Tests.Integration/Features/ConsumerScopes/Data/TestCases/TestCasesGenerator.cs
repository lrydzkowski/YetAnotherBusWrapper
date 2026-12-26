namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IConsumerScopesTestCase> Generate()
    {
        yield return new T01ScopedDependency();
        yield return new T02MissingDependency();
        yield return new T03SingletonConsumer();
    }
}
