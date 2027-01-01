using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers an enabled topic and a disabled subscription with undefined DisabledHealthStatus and HealthCheck values and
// MaxDeliveryCount 0.
// Expect: Host start fails with one OptionsValidationException that lists only the DisabledHealthStatus of the
// subscription.
internal class T66DisabledSubscriptionWithUndefinedDisabledHealthStatus : IOptionsValidationTestCase
{
    public int TestCaseId => 66;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.Enabled = false;
                            options.DisabledHealthStatus = (HealthStatus)99;
                            options.HealthCheck = (HealthCheckKind)99;
                            options.MaxDeliveryCount = 0;
                        }
                    )
                );
            }
        );
    }
}
