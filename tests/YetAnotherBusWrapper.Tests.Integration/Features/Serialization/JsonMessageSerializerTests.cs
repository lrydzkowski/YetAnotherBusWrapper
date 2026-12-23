using System.Text.Json;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization;

public class JsonMessageSerializerTests
{
    [Fact]
    public void CreateDefaultOptions_ShouldReturnIndependentInstances()
    {
        JsonSerializerOptions changedOptions = JsonMessageSerializer.CreateDefaultOptions();
        changedOptions.PropertyNamingPolicy = null;
        changedOptions.Converters.Clear();

        JsonSerializerOptions options = JsonMessageSerializer.CreateDefaultOptions();

        Assert.NotSame(changedOptions, options);
        Assert.Same(JsonNamingPolicy.CamelCase, options.PropertyNamingPolicy);
        Assert.Single(options.Converters);
    }

    [Fact]
    public void Constructor_ShouldRejectMissingOptions()
    {
        Assert.Throws<ArgumentNullException>("jsonSerializerOptions", () => new JsonMessageSerializer(null!));
    }
}
