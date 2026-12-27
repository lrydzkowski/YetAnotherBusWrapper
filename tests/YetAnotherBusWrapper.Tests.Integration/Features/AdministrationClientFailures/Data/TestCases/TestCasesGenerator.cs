namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IAdministrationClientFailuresTestCase> Generate()
    {
        yield return new T01CreationFailureContinuesStartup();
        yield return new T02CreationFailureFailsStartup();
        yield return new T03CreationFailureOfRequiredTopicFailsStartup();
        yield return new T04DeletionFailureContinuesShutdown();
        yield return new T05DeletionFailureInOneOfTwoNamespaces();
        yield return new T06DeletionFailureDuringStartupRollback();
    }
}
