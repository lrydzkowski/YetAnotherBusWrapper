namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IInstanceSuffixTestCase> Generate()
    {
        yield return new T01DefaultProviderWithoutAutoDeleteOnIdle();
        yield return new T02DefaultProviderWithAutoDeleteOnIdle();
        yield return new T03DefaultProviderWithoutInstanceSuffix();
        yield return new T04EnvironmentProviderWithoutAutoDeleteOnIdle();
        yield return new T05DefaultProviderWithoutCreateOnStartup();
        yield return new T06EnvironmentProviderWithoutCreateOnStartup();
    }
}
