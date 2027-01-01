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
        SubscriptionOptionsValidator validator = new(
            new YetAnotherBusWrapperRegistry(),
            Substitute.For<IOptionsMonitor<TopicOptions>>()
        );

        ValidateOptionsResult result = validator.Validate(null, new SubscriptionOptions { SubscriptionName = " " });

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.Contains("has a blank SubscriptionName", failure);
    }
}
