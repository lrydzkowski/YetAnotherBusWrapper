using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers valid queue 'orders', then topic 'orders' for the same message type, and catches the rejection of the
// topic. The options of the topic have an invalid DuplicateDetectionWindow.
// Expect: Host starts, because the options of the rejected topic aren't validated.
internal class T35CaughtTopicRejection : IOptionsValidationTestCase
{
    public int TestCaseId => 35;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
        builder.Services.Configure<TopicOptions>(
            "orders",
            options => options.DuplicateDetectionWindow = TimeSpan.FromDays(8)
        );
        Assert.Throws<InvalidOperationException>(() => builder.AddTopic<OrderPlaced>("orders"));
    }
}
