namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IEntityBuildersTestCase> Generate()
    {
        yield return new T01QueueWithConsumer();
        yield return new T02TopicWithSubscriptions();
        yield return new T03OneConsumerForSeveralEntities();
        yield return new T04SendOnlyEntitiesWithoutCallback();
    }
}
