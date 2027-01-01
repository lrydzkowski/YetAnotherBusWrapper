namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IRetriesAndDeadLetteringTestCase> Generate()
    {
        yield return new T01ConsumerAlwaysThrows();
        yield return new T02ConsumerThrowsOnce();
        yield return new T03BodyIsNotValidJson();
        yield return new T04BodyDeserializesToNull();
        yield return new T05SessionConsumerAlwaysThrows();
        yield return new T06SessionConsumerThrowsOnceKeepsOrder();
        yield return new T07ConsumerDeadLetters();
        yield return new T08SessionConsumerDeadLetters();
        yield return new T09SubscriptionConsumerDeadLetters();
        yield return new T10SessionSubscriptionConsumerDeadLetters();
        yield return new T11ReasonAndDescriptionTooLong();
        yield return new T12ConsumerDeadLettersWhileStopping();
        yield return new T13NestedDeadLetterException();
        yield return new T14BodyIsEmpty();
        yield return new T15CustomSerializerThrows();
        yield return new T16CustomSerializerDeadLetters();
        yield return new T17LockLostBeforeDeadLettering();
        yield return new T18ReasonCutBetweenSurrogates();
        yield return new T19ConsumerThrowsCancellationWhileRunning();
        yield return new T20SubscriptionConsumerAlwaysThrows();
        yield return new T21LockLossCancelsQueueConsumer();
        yield return new T22LockLossCancelsSubscriptionConsumer();
        yield return new T23LockLossCancelsSessionConsumer();
    }
}
