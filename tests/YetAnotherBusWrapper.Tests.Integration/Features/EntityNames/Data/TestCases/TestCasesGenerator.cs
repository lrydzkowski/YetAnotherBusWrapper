namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IEntityNamesTestCase> Generate()
    {
        yield return new T01WithoutInstanceSuffix();
        yield return new T02WithInstanceSuffix();
        yield return new T03NameWithSeparatorsAndMixedCase();
        yield return new T04NameAtLimit();
        yield return new T05LongNameWithInstanceSuffix();
        yield return new T06LongInstanceName();
        yield return new T07InstanceNameWithLeadingAndTrailingHyphens();
        yield return new T08CutEndingOnSeparators();
        yield return new T09GenericProviderRegistration();
        yield return new T10EnvironmentProviderWithWebsiteInstanceId();
        yield return new T11EnvironmentProviderMachineName();
        yield return new T12InstanceNameWithoutLettersOrDigits();
    }
}
