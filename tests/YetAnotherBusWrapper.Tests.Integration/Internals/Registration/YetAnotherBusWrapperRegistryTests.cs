using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Registration;

public class YetAnotherBusWrapperRegistryTests
{
    [Fact]
    public void GetQueue_ShouldThrowWhenQueueIsNotRegistered()
    {
        YetAnotherBusWrapperRegistry registry = new();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
                registry.GetQueue("orders")
        );

        Assert.Equal("Queue 'orders' isn't registered.", exception.Message);
    }

    [Fact]
    public void GetTopic_ShouldThrowWhenTopicIsNotRegistered()
    {
        YetAnotherBusWrapperRegistry registry = new();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
                registry.GetTopic("prices")
        );

        Assert.Equal("Topic 'prices' isn't registered.", exception.Message);
    }

    [Fact]
    public void GetSubscription_ShouldThrowWhenSubscriptionIsNotRegistered()
    {
        YetAnotherBusWrapperRegistry registry = new();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
                registry.GetSubscription("prices/cache")
        );

        Assert.Equal("Subscription 'prices/cache' isn't registered.", exception.Message);
    }
}
