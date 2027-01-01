using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers five queues whose QueueName has a space, has 261 characters, starts with a period, ends with a slash, or
// both starts with a hyphen and contains an asterisk.
// Expect: Host start fails with an OptionsValidationException for each queue that names QueueName and the broken rule.
// The last queue breaks two rules and both are listed.
internal class T54InvalidQueueNames : IOptionsValidationTestCase
{
    public int TestCaseId => 54;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "invalid-character",
            queue => queue.Options.Configure(options => options.QueueName = "orders new")
        );
        builder.AddQueue<OrderPlaced>(
            "too-long",
            queue => queue.Options.Configure(options => options.QueueName = new string('a', 261))
        );
        builder.AddQueue<OrderPlaced>(
            "first-character",
            queue => queue.Options.Configure(options => options.QueueName = ".orders")
        );
        builder.AddQueue<OrderPlaced>(
            "last-character",
            queue => queue.Options.Configure(options => options.QueueName = "orders/")
        );
        builder.AddQueue<OrderPlaced>(
            "two-rules",
            queue => queue.Options.Configure(options => options.QueueName = "-orders*1")
        );
    }
}
