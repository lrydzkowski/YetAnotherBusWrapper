using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled queue, a disabled topic with a subscription, and an enabled topic with a disabled subscription.
// The names of the disabled entities and of the subscription of the disabled topic break the naming rules.
// Expect: The host starts and stops without an exception.
internal class T58DisabledEntitiesWithInvalidNames : IOptionsValidationTestCase
{
    public int TestCaseId => 58;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "new orders",
            queue => queue.Options.Configure(options => options.Enabled = false)
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.Enabled = false;
                        options.TopicName = "order*events";
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("order archive");
            }
        );
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic => topic.AddSubscription<RecordingConsumer<ReportGenerated>>(
                "report archive",
                subscription => subscription.Options.Configure(options => options.Enabled = false)
            )
        );
    }
}
