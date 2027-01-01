namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IDefaultEntityNamesTestCase> Generate()
    {
        yield return new T01WithoutInstanceSuffix();
        yield return new T02WithInstanceSuffix();
        yield return new T03NamesWithSeparatorsAndMixedCase();
        yield return new T04NamesLongerThanLimit();
        yield return new T05StartupLog();
        yield return new T06SendOnlyQueueWithoutLettersOrDigits();
        yield return new T07SendOnlyTopicWithoutLettersOrDigits();
        yield return new T08SubscriptionWithoutLettersOrDigits();
        yield return new T09NamesAtLimit();
    }
}
