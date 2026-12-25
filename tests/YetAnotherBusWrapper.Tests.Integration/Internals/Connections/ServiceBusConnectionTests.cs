using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Connections;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Connections;

public class ServiceBusConnectionTests
{
    private const string FullyQualifiedNamespace = "example.servicebus.windows.net";

    private readonly TokenCredential _credential = Substitute.For<TokenCredential>();

    [Fact]
    public void ToString_ShouldNotContainConnectionString()
    {
        ConnectionStringConnection connection = new("Endpoint=sb://example/;SharedAccessKey=secret");

        Assert.Equal(nameof(ConnectionStringConnection), connection.ToString());
    }

    [Fact]
    public void ToString_ShouldNotContainNamespaceOrCredential()
    {
        TokenCredentialConnection connection = new(FullyQualifiedNamespace, _credential);

        Assert.Equal(nameof(TokenCredentialConnection), connection.ToString());
    }

    [Fact]
    public void Equals_ShouldIgnoreNamespaceCasing()
    {
        TokenCredentialConnection connection = new(FullyQualifiedNamespace, _credential);
        TokenCredentialConnection other = new(FullyQualifiedNamespace.ToUpperInvariant(), _credential);

        Assert.True(connection.Equals(other));
        Assert.Equal(connection.GetHashCode(), other.GetHashCode());
    }

    [Fact]
    public void Equals_ShouldReturnFalseForDifferentNamespace()
    {
        TokenCredentialConnection connection = new(FullyQualifiedNamespace, _credential);
        TokenCredentialConnection other = new("other.servicebus.windows.net", _credential);

        Assert.False(connection.Equals(other));
    }

    [Fact]
    public void Equals_ShouldReturnFalseForDifferentCredentialInstance()
    {
        TokenCredentialConnection connection = new(FullyQualifiedNamespace, _credential);
        TokenCredentialConnection other = new(FullyQualifiedNamespace, Substitute.For<TokenCredential>());

        Assert.False(connection.Equals(other));
    }

    [Fact]
    public void Equals_ShouldReturnFalseForNull()
    {
        TokenCredentialConnection connection = new(FullyQualifiedNamespace, _credential);

        Assert.False(connection.Equals(null));
    }
}
