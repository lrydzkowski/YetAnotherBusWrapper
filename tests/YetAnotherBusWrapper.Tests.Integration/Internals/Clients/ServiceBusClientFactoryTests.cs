using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Clients;

public class ServiceBusClientFactoryTests
{
    private const string MissingAuthenticationError =
        "Namespace options set neither ConnectionString nor FullyQualifiedNamespace with Credential. "
        + "Options validation should have rejected them.";

    [Theory]
    [InlineData(null)]
    [InlineData("client-factory.invalid")]
    public void CreateClient_ShouldRejectNamespaceWithoutAuthentication(string? fullyQualifiedNamespace)
    {
        NamespaceOptions options = new() { FullyQualifiedNamespace = fullyQualifiedNamespace };

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => ServiceBusClientFactory.CreateClient(options));

        Assert.Equal(MissingAuthenticationError, exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("client-factory.invalid")]
    public void CreateAdministrationClient_ShouldRejectNamespaceWithoutAuthentication(string? fullyQualifiedNamespace)
    {
        NamespaceOptions options = new() { FullyQualifiedNamespace = fullyQualifiedNamespace };

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => ServiceBusClientFactory.CreateAdministrationClient(options)
        );

        Assert.Equal(MissingAuthenticationError, exception.Message);
    }
}
