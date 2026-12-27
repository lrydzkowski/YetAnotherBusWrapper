using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with out-of-range ClientRetry values, and a topic with an 8 day
// DuplicateDetectionWindow that uses it.
// Expect: Host start fails with an AggregateException that lists the three invalid namespace values and the invalid
// topic value.
internal class T07TopicWithInvalidValues : IOptionsValidationTestCase
{
    public int TestCaseId => 7;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.ClientRetry = new ClientRetryOptions
                    {
                        MaxRetries = 101,
                        TryTimeout = TimeSpan.FromSeconds(-1),
                        MaxDelay = TimeSpan.FromSeconds(-1)
                    };
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(
                options =>
                {
                    options.TopicName = scope.GetTopicName("orders");
                    options.DuplicateDetectionWindow = TimeSpan.FromDays(8);
                }
            )
        );
    }
}
