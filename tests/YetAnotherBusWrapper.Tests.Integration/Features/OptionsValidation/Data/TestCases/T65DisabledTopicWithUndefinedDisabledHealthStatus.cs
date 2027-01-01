using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without connection settings, and a disabled topic with an undefined
// DisabledHealthStatus value, a blank TopicName, and a subscription with MaxDeliveryCount 0.
// Expect: Host start fails with one OptionsValidationException that lists only the DisabledHealthStatus of the topic.
internal class T65DisabledTopicWithUndefinedDisabledHealthStatus : IOptionsValidationTestCase
{
    public int TestCaseId => 65;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.Enabled = false;
                        options.DisabledHealthStatus = (HealthStatus)99;
                        options.TopicName = " ";
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(options => options.MaxDeliveryCount = 0)
                );
            }
        );
    }
}
