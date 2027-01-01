using Microsoft.Extensions.Options;
using NSubstitute;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Options;

public class QueueConsumerOptionsValidatorTests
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
        QueueConsumerOptionsValidator validator = new(entityEnabledReader);

        ValidateOptionsResult result = validator.Validate(null, new QueueConsumerOptions { MaxConcurrentCalls = 0 });

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.Contains("MaxConcurrentCalls 0, which must be at least 1.", failure);
    }
}
