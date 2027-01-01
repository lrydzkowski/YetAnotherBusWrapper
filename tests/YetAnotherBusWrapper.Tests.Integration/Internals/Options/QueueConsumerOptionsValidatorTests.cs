using Microsoft.Extensions.Options;
using NSubstitute;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Options;

public class QueueConsumerOptionsValidatorTests
{
    [Fact]
    public void Validate_ShouldCheckValuesWhenNameIsNull()
    {
        QueueConsumerOptionsValidator validator = new(Substitute.For<IOptionsMonitor<QueueOptions>>());

        ValidateOptionsResult result = validator.Validate(null, new QueueConsumerOptions { MaxConcurrentCalls = 0 });

        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures);
        Assert.Contains("MaxConcurrentCalls 0, which must be at least 1.", failure);
    }
}
