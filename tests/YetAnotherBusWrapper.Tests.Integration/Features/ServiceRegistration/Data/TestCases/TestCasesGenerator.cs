namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IServiceRegistrationTestCase> Generate()
    {
        yield return new T01RegistrationsSplitAcrossCalls();
        yield return new T02DisableHostedServicesInSecondCall();
        yield return new T03SameMessageTypeInBothCalls();
    }
}
