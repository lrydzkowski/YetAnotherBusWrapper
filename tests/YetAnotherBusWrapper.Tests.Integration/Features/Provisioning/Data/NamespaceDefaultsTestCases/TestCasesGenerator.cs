namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<INamespaceQueueDefaultsTestCase> Generate()
    {
        yield return new T01CreateOnStartupInNamespace();
        yield return new T02CreateOnStartupOnQueue();
        yield return new T03FailureWithNamespaceSettingOn();
        yield return new T04FailureWithNamespaceSettingOff();
        yield return new T05FailureWithNamespaceSettingOnOverridden();
        yield return new T06FailureWithNamespaceSettingOffOverridden();
        yield return new T07NamedNamespace();
        yield return new T08OwnNamespace();
    }
}
