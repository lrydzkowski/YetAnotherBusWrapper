using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers five topics whose TopicName has a space, has 261 characters, starts with a period, ends with a slash, or
// both starts with a hyphen and contains an asterisk.
// Expect: Host start fails with an OptionsValidationException for each topic that names TopicName and the broken rule.
// The last topic breaks two rules and both are listed.
internal class T55InvalidTopicNames : IOptionsValidationTestCase
{
    public int TestCaseId => 55;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "invalid-character",
            topic => topic.Options.Configure(options => options.TopicName = "orders new")
        );
        builder.AddTopic<OrderPlaced>(
            "too-long",
            topic => topic.Options.Configure(options => options.TopicName = new string('a', 261))
        );
        builder.AddTopic<OrderPlaced>(
            "first-character",
            topic => topic.Options.Configure(options => options.TopicName = ".orders")
        );
        builder.AddTopic<OrderPlaced>(
            "last-character",
            topic => topic.Options.Configure(options => options.TopicName = "orders/")
        );
        builder.AddTopic<OrderPlaced>(
            "two-rules",
            topic => topic.Options.Configure(options => options.TopicName = "-orders*1")
        );
    }
}
