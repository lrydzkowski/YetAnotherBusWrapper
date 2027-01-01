namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IOptionsInstancesTestCase> Generate()
    {
        yield return new T01OneRegistrationOfEachKind();
        yield return new T02SeveralNamespacesEntitiesAndSubscriptions();
    }
}
