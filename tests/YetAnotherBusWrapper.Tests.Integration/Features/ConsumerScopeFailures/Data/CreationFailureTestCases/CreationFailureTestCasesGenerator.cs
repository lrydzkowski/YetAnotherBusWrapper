namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.CreationFailureTestCases;

internal static class CreationFailureTestCasesGenerator
{
    public static IEnumerable<IScopeCreationFailuresTestCase> Generate()
    {
        yield return new T01ServiceProviderDisposed();
    }
}
