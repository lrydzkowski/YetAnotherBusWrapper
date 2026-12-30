namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ISendingTestCase> Generate()
    {
        yield return new T01SingleMessage();
        yield return new T02ConfiguredJsonSerializerOptions();
        yield return new T03ReplacedMessageSerializer();
        yield return new T04MessagePropertiesFromContent();
        yield return new T05ActionRunsAfterSerialization();
        yield return new T06MessageIdFromLongContent();
        yield return new T07MessageIdFromContentWithoutLettersOrDigits();
        yield return new T08MessageIdFromNonAsciiContent();
        yield return new T09MessageIdFromNull();
        yield return new T10SendWithTokenOnly();
        yield return new T11CancelledSendWithTokenOnly();
        yield return new T12MessageIdFromContentAtLimit();
        yield return new T13MessageIdFromContentOverLimit();
        yield return new T14MessageIdFromEmptyContent();
        yield return new T15MessageIdFromWhitespace();
    }
}
