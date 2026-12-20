namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ISerializationTestCase> Generate()
    {
        yield return new T01JsonSerializerOptionsRoundTrip();
        yield return new T02CustomSerializerRoundTrip();
        yield return new T03JsonSerializerOptionsMismatch();
    }
}
