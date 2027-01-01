using Microsoft.Extensions.Options;
using NSubstitute;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Options;

public class SubscriptionOptionsValidatorTests
{
    [Fact]
    public void Validate_ShouldCheckValuesWhenNameIsNull()
    {
        EntityEnabledReader entityEnabledReader = new(
            Substitute.For<IOptionsMonitor<QueueOptions>>(),
            [],
            [],
            Substitute.For<IOptionsMonitor<TopicOptions>>(),
            [],
            []
        );
        SubscriptionOptionsValidator validator = new(new YetAnotherBusWrapperRegistry(), entityEnabledReader);

        ValidateOptionsResult result = validator.Validate(null, new SubscriptionOptions { SubscriptionName = " " });

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.Contains("has a blank SubscriptionName", failure);
    }
}
