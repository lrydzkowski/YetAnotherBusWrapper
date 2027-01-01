namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IAdministrationTimeoutsTestCase> Generate()
    {
        yield return new T01TimeoutContinuesStartup();
        yield return new T02TimeoutFailsStartup();
        yield return new T03CancelledStartupWithFailureSettingOff();
        yield return new T04CancelledStartupWithFailureSettingOn();
        yield return new T05CancelledStartupDuringRetry();
    }
}
