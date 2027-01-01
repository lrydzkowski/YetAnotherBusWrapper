using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without connection settings, and a disabled queue with an undefined
// DisabledHealthStatus value, an undefined HealthCheck value, MaxDeliveryCount 0, and a queue consumer with
// MaxConcurrentCalls 0.
// Expect: Host start fails with one OptionsValidationException that lists only the DisabledHealthStatus of the queue.
internal class T64DisabledQueueWithUndefinedDisabledHealthStatus : IOptionsValidationTestCase
{
    public int TestCaseId => 64;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.Enabled = false;
                        options.DisabledHealthStatus = (HealthStatus)99;
                        options.HealthCheck = (HealthCheckKind)99;
                        options.MaxDeliveryCount = 0;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(options => options.MaxConcurrentCalls = 0);
            }
        );
    }
}
