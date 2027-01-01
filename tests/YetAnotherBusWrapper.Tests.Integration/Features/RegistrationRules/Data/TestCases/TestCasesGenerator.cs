namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IRegistrationRulesTestCase> Generate()
    {
        yield return new T01SecondQueueForMessageType();
        yield return new T02TopicForMessageTypeWithQueue();
        yield return new T03QueueForMessageTypeWithTopic();
        yield return new T04SecondTopicForMessageType();
        yield return new T09SameSubscriptionTwice();
        yield return new T10ValidRegistrations();
        yield return new T11SecondQueueConsumer();
        yield return new T12SecondMessageTypeForQueue();
        yield return new T13SecondMessageTypeForTopic();
        yield return new T20TopicWithNameOfQueue();
        yield return new T21QueueWithNameOfTopic();
        yield return new T22SharedNameForDifferentMessageTypes();
        yield return new T23SameQueueTwice();
        yield return new T24SameTopicTwice();
        yield return new T25SecondConsumerWithSeveralQueues();
        yield return new T27SameSubscriptionTwiceWithSeveralTopics();
        yield return new T28SameQueueTwiceWithCallbacks();
        yield return new T29SecondConsumerInQueueCallback();
        yield return new T30SameTopicTwiceWithCallbacks();
        yield return new T31SameSubscriptionTwiceInTopicCallback();
        yield return new T32TopicWithNameOfQueueWithCallbacks();
        yield return new T33DefaultNamespaceTwice();
        yield return new T34NamedNamespaceTwice();
        yield return new T35BlankNamespaceName();
        yield return new T36QueueWithBlankNamespaceName();
        yield return new T37TopicWithBlankNamespaceName();
        yield return new T38DefaultAndNamedNamespaces();
        yield return new T39BlankQueueName();
        yield return new T40BlankTopicName();
        yield return new T41BlankSubscriptionName();
        yield return new T42SubscriptionNameWithSlash();
        yield return new T43QueueAndTopicNamesWithSlash();
    }
}
