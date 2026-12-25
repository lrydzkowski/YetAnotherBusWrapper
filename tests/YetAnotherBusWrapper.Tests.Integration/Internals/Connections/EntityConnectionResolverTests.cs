using YetAnotherBusWrapper.Connections;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Connections;

public class EntityConnectionResolverTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("example.servicebus.windows.net")]
    public void Resolve_ShouldThrowWhenConnectionSettingsAreIncomplete(string? fullyQualifiedNamespace)
    {
        QueueOptions options = new() { FullyQualifiedNamespace = fullyQualifiedNamespace };

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => EntityConnectionResolver.Resolve(options));

        Assert.StartsWith(
            "Entity options set neither ConnectionString nor FullyQualifiedNamespace with Credential.",
            exception.Message
        );
    }
}
