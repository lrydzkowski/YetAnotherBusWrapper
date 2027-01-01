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
        IOptionsMonitor<QueueOptions> queueOptions = Substitute.For<IOptionsMonitor<QueueOptions>>();
        queueOptions.Get("orders").Returns(new QueueOptions { Enabled = true });
        EntityEnabledReader entityEnabledReader = new(
            queueOptions,
            [],
            [],
            Substitute.For<IOptionsMonitor<TopicOptions>>(),
            [],
            []
        );
        NamespaceOptionsValidator validator = new(registry, entityEnabledReader);

        ValidateOptionsResult result = validator.Validate(null, new NamespaceOptions());

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.StartsWith("Default namespace", failure);
    }
}
