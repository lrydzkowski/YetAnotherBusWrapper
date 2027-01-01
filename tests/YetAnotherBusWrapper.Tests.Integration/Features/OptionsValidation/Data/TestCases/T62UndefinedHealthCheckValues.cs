using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue and a subscription with undefined HealthCheck and DisabledHealthStatus values, and a topic with an
// undefined DisabledHealthStatus value.
// Expect: Host start fails with an AggregateException that holds one failure for each of the three entities. Each
// failure names the undefined options and their allowed values.
internal class T62UndefinedHealthCheckValues : IOptionsValidationTestCase
{
    public int TestCaseId => 62;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("invoices");
                    options.HealthCheck = (HealthCheckKind)99;
                    options.DisabledHealthStatus = (HealthStatus)99;
                }
            )
        );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.DisabledHealthStatus = (HealthStatus)99;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.HealthCheck = (HealthCheckKind)99;
                            options.DisabledHealthStatus = (HealthStatus)99;
                        }
                    )
                );
            }
        );
    }
}
