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
        yield return new T12TopicInNamespaceWithoutConnection();
        yield return new T13NamespaceWithConnectionStringAndHostName();
        yield return new T14NamespaceWithHostNameWithoutCredential();
        yield return new T15NamespaceWithConnectionStringAndCredential();
        yield return new T16NamespaceWithUriAsHostName();
        yield return new T17NamespaceWithSemicolonInHostName();
        yield return new T18CredentialFromRegisteredService();
        yield return new T19DisabledQueueInNamespaceWithInvalidAuthentication();
        yield return new T20NamespaceWithCredentialWithoutHostName();
        yield return new T21NamespaceWithAdministrationCredentialWithoutHostName();
        yield return new T22NamespaceWithAdministrationConnectionStringAndCredential();
        yield return new T23DisabledTopicInNamespaceWithInvalidAdministration();
        yield return new T24NamespaceWithAdministrationCredential();
        yield return new T25QueueInNamespaceWithUndefinedTransportType();
        yield return new T26TopicInNamespaceWithUndefinedTransportType();
        yield return new T27DisabledTopicInNamespaceWithUndefinedTransportType();
        yield return new T28MissingTopicName();
        yield return new T29MissingSubscriptionName();
        yield return new T30NamespaceWithoutClientRetry();
        yield return new T31SubscriptionOptionsWithoutConsumer();
        yield return new T32InvalidQueueAndConsumerInCallback();
        yield return new T33InvalidSubscriptionInCallback();
        yield return new T34MissingTopicNameInCallback();
        yield return new T35CaughtTopicRejection();
        yield return new T36DefaultNamespaceWithoutConnection();
        yield return new T37NamespaceWithInvalidAuthentication();
        yield return new T38NamespaceWithInvalidClientOptions();
        yield return new T39QueueWithUnregisteredNamespace();
        yield return new T40TopicWithUnregisteredNamespace();
        yield return new T41UnusedNamespaceWithInvalidSettings();
        yield return new T42InvalidNamespaceWithDisabledEntities();
        yield return new T43DisabledEntitiesWithUnregisteredNamespace();
        yield return new T44NamespaceWithCredentials();
        yield return new T45QueueWithUnregisteredDefaultNamespace();
        yield return new T46InvalidQueueInInvalidNamespace();
        yield return new T48BlankQueueName();
        yield return new T49BlankTopicName();
        yield return new T50BlankSubscriptionName();
        yield return new T51BlankSubscriptionNameWithoutConsumer();
        yield return new T52InvalidShutdownTimeouts();
        yield return new T53InfiniteShutdownTimeouts();
        yield return new T54InvalidQueueNames();
        yield return new T55InvalidTopicNames();
        yield return new T56InvalidSubscriptionNames();
        yield return new T57InvalidDefaultNames();
        yield return new T58DisabledEntitiesWithInvalidNames();
        yield return new T59InvalidLogicalNamesWithExplicitNames();
    }
}
