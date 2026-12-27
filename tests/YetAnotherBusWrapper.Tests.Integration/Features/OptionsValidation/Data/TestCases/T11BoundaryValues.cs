using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace, a queue, and a queue consumer with every option set to its minimum or maximum
// allowed value, with CreateOnStartup enabled.
// Expect: Host starts without errors and the queue is created on startup.
internal class T11BoundaryValues : IOptionsValidationTestCase
{
    public int TestCaseId => 11;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.ClientRetry = new ClientRetryOptions
                    {
                        MaxRetries = 100,
                        TryTimeout = TimeSpan.FromHours(1),
                        MaxDelay = TimeSpan.Zero
                    };
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.CreateOnStartup = true;
                        options.FailStartupOnProvisioningError = true;
                        options.MaxDeliveryCount = 1;
                        options.DuplicateDetectionWindow = TimeSpan.FromSeconds(20);
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(
                        options =>
                        {
                            options.MaxConcurrentCalls = 1;
                            options.PrefetchCount = 0;
                            options.MaxAutoLockRenewalDuration = Timeout.InfiniteTimeSpan;
                            options.MaxConcurrentSessions = 1;
                            options.SessionIdleTimeout = TimeSpan.FromMilliseconds(1);
                        }
                    );
            }
        );
    }
}
