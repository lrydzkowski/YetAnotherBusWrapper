namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IServiceRegistrationTestCase> Generate()
    {
        yield return new T01RegistrationsSplitAcrossCalls();
        yield return new T02DisableHostedServicesInSecondCall();
        yield return new T03SameMessageTypeInBothCalls();
        yield return new T04SameQueueInBothCalls();
        yield return new T05TopicWithNameOfQueueInSecondCall();
        yield return new T07DefaultNamespaceInBothCalls();
        yield return new T08NamedNamespaceInBothCalls();
        yield return new T09NamespaceInSecondCall();
    }
}
