namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IDuplicateDetectionTestCase> Generate()
    {
        yield return new T01SameMessageIdInSeparateSends();
        yield return new T02DifferentMessageIds();
        yield return new T03SameMessageIdInOneCollection();
        yield return new T04DuplicateDetectionOff();
        yield return new T05TopicSameMessageIdInSeparateSends();
        yield return new T06TopicDuplicateDetectionOff();
        yield return new T07ContentDifferingInSeparatorPosition();
        yield return new T08LongContentWithCommonPrefix();
        yield return new T09ContentDifferingInCase();
    }
}
