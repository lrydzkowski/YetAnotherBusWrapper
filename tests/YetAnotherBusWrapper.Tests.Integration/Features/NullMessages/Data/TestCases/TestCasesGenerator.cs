namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<INullMessagesTestCase> Generate()
    {
        yield return new T01SingleNullMessage();
        yield return new T02NullInCollection();
        yield return new T03SingleNullToBestEffortQueue();
        yield return new T04NullInCollectionToBestEffortQueue();
        yield return new T05SingleNullToDisabledQueue();
        yield return new T06NullInCollectionToDisabledQueue();
        yield return new T07SingleNullToDisabledBestEffortQueue();
        yield return new T08NullInCollectionToDisabledBestEffortQueue();
    }
}
