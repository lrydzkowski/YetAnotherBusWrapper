using Microsoft.Extensions.Options;
using NSubstitute;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Options;

public class NamespaceOptionsValidatorTests
{
    [Fact]
    public void Validate_ShouldCheckDefaultNamespaceWhenNameIsNull()
    {
        YetAnotherBusWrapperRegistry registry = new();
        registry.AddQueue(new QueueRegistration(typeof(string), "orders", () => NamespaceNames.Default, _ => { }));
        IOptionsFactory<QueueOptions> queueOptionsFactory = Substitute.For<IOptionsFactory<QueueOptions>>();
        queueOptionsFactory.Create("orders").Returns(new QueueOptions { Enabled = true });
        NamespaceOptionsValidator validator = new(
            registry,
            queueOptionsFactory,
            Substitute.For<IOptionsFactory<TopicOptions>>()
        );

        ValidateOptionsResult result = validator.Validate(null, new NamespaceOptions());

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.StartsWith("Default namespace", failure);
    }
}
