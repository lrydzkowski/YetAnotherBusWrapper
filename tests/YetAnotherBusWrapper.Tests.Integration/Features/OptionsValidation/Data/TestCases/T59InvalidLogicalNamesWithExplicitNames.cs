using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue and a topic whose logical entity names contain spaces, with a valid QueueName and TopicName.
// Expect: The host starts, and the queue and the topic use the names from the options.
internal class T59InvalidLogicalNamesWithExplicitNames : IOptionsValidationTestCase
{
    public int TestCaseId => 59;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "new orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
        builder.AddTopic<OrderPlaced>(
            "order events",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("events"))
        );
    }
}
