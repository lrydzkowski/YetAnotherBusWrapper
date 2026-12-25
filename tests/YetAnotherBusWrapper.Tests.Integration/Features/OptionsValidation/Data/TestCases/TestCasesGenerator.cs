namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IOptionsValidationTestCase> Generate()
    {
        yield return new T01MissingConnectionString();
        yield return new T02MissingQueueName();
        yield return new T03DisabledQueueWithoutValues();
        yield return new T04ValuesFromRegisteredServices();
        yield return new T05QueueWithInvalidValues();
        yield return new T06QueueConsumerWithInvalidValues();
        yield return new T07TopicWithInvalidValues();
        yield return new T08SubscriptionWithInvalidValues();
        yield return new T09DisabledQueueWithInvalidValues();
        yield return new T10InvalidQueueAndQueueConsumer();
        yield return new T11BoundaryValues();
        yield return new T12TopicWithoutConnectionStringOrNamespace();
        yield return new T13QueueWithConnectionStringAndNamespace();
        yield return new T14QueueWithNamespaceWithoutCredential();
        yield return new T15TopicWithCredentialAndConnectionString();
        yield return new T16QueueWithNamespaceAsUri();
        yield return new T17TopicWithNamespaceContainingSemicolon();
        yield return new T18CredentialFromRegisteredService();
        yield return new T19DisabledQueueWithInvalidAuthenticationSettings();
        yield return new T20QueueWithCredentialWithoutNamespace();
        yield return new T21QueueWithAdministrationCredentialWithoutNamespace();
        yield return new T22TopicWithAdministrationConnectionStringAndCredential();
        yield return new T23DisabledTopicWithInvalidAdministrationSettings();
        yield return new T24QueueWithAdministrationCredential();
        yield return new T25QueueWithUndefinedTransportType();
        yield return new T26TopicWithUndefinedTransportType();
        yield return new T27DisabledTopicWithUndefinedTransportType();
        yield return new T28MissingTopicName();
        yield return new T29MissingSubscriptionName();
        yield return new T30QueueWithoutClientRetry();
        yield return new T31SubscriptionOptionsWithoutConsumer();
    }
}
