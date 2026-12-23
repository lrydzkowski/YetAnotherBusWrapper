namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ISeveralEntitiesTestCase> Generate()
    {
        yield return new T01KeyedSendersForTwoQueues();
        yield return new T02KeyedSendersForQueueAndTopic();
        yield return new T03UnkeyedSenderIsAmbiguous();
        yield return new T04OneEntityDisposedSynchronously();
        yield return new T05OneEntityDisposedAsynchronously();
        yield return new T06OneConsumerForTwoTopics();
        yield return new T07OneConsumerForTwoQueues();
        yield return new T08UnnamedConsumersForQueueAndTopic();
    }
}
