namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ISerializationTestCase> Generate()
    {
        yield return new T01JsonSerializerOptionsRoundTrip();
        yield return new T02CustomSerializerRoundTrip();
        yield return new T03JsonSerializerOptionsMismatch();
    }

    public static IEnumerable<IEntitySerializerTestCase> GenerateEntitySerializerTestCases()
    {
        yield return new T04IntegerEnumsNextToDefaults();
        yield return new T05OwnSerializerIgnoresJsonSerializerOptions();
        yield return new T06OwnSerializerIgnoresUseMessageSerializer();
        yield return new T07SubscriptionUsesTopicSerializer();
        yield return new T08HostRegistersJsonSerializerOptions();
        yield return new T09UseMessageSerializerSelectsJson();
    }
}
