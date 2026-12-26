namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<INamespaceTopicDefaultsTestCase> Generate()
    {
        yield return new T01CreateOnStartupInNamespace();
        yield return new T02CreateOnStartupOnEntities();
        yield return new T03TopicSettingOffWithNamespaceSettingOn();
        yield return new T04TopicFailureWithNamespaceSettingOn();
        yield return new T05TopicFailureWithNamespaceSettingOff();
        yield return new T06TopicFailureWithNamespaceSettingOnOverridden();
        yield return new T07TopicFailureWithNamespaceSettingOffOverridden();
        yield return new T08SubscriptionFailureWithNamespaceSettingOn();
        yield return new T09SubscriptionFailureWithNamespaceSettingOff();
        yield return new T10SubscriptionFailureWithNamespaceSettingOnOverridden();
        yield return new T11SubscriptionFailureWithNamespaceSettingOffOverridden();
        yield return new T12NamedNamespace();
        yield return new T13OwnNamespace();
        yield return new T14SubscriptionSettingOffWithNamespaceSettingOn();
        yield return new T15TopicSettingOnWithNamespaceSettingOff();
    }
}
