namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IHealthChecksTestCase> Generate()
    {
        yield return new T01ExistingEntities();
        yield return new T02ExistingEntitiesWithPeekCheck();
        yield return new T03MissingEntities();
        yield return new T04MissingEntitiesWithPeekCheck();
        yield return new T05DisabledQueueAndTopic();
        yield return new T06DisabledSubscription();
        yield return new T07SessionEntitiesWithPeekCheck();
        yield return new T08HealthChecksWithoutBusRegistration();
        yield return new T09InstanceSuffix();
        yield return new T10DisabledHealthStatus();
        yield return new T11DisabledSubscriptionHealthStatus();
        yield return new T12EnabledEntitiesIgnoreDisabledHealthStatus();
        yield return new T13DisabledHealthStatusFromConfiguration();
        yield return new T14CredentialFailsToGetToken();
        yield return new T15DisabledTopicHealthCheck();
        yield return new T16InvalidTopicOptions();
        yield return new T17HealthChecksAddedTwice();
        yield return new T18DisabledQueueHealthCheck();
        yield return new T19DisabledSubscriptionHealthCheck();
        yield return new T20InvalidQueueAndSubscriptionOptions();
        yield return new T21NamesWithSeparatorsAndMixedCase();
        yield return new T22NamesWithSeparatorsAndMixedCaseWithPeekCheck();
    }
}
