namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IRegistrationRulesTestCase> Generate()
    {
        yield return new T01SecondQueueForMessageType();
        yield return new T02TopicForMessageTypeWithQueue();
        yield return new T03QueueForMessageTypeWithTopic();
        yield return new T04SecondTopicForMessageType();
        yield return new T05QueueConsumerWithoutEntity();
        yield return new T06TopicConsumerWithoutEntity();
        yield return new T07QueueConsumerForTopic();
        yield return new T08TopicConsumerForQueue();
        yield return new T09SameSubscriptionTwice();
        yield return new T10ValidRegistrations();
        yield return new T11SecondQueueConsumer();
        yield return new T12SecondMessageTypeForQueue();
        yield return new T13SecondMessageTypeForTopic();
        yield return new T14QueueConsumerWithSeveralQueues();
        yield return new T15TopicConsumerWithSeveralTopics();
        yield return new T16QueueConsumerWithUnknownName();
        yield return new T17TopicConsumerWithUnknownName();
        yield return new T18QueueConsumerForOtherMessageType();
        yield return new T19TopicConsumerForOtherMessageType();
        yield return new T20TopicWithNameOfQueue();
        yield return new T21QueueWithNameOfTopic();
        yield return new T22SharedNameForDifferentMessageTypes();
        yield return new T23SameQueueTwice();
        yield return new T24SameTopicTwice();
        yield return new T25SecondConsumerForNamedQueue();
        yield return new T26QueueConsumerWithSeveralTopics();
        yield return new T27SameSubscriptionTwiceOnNamedTopic();
    }
}
