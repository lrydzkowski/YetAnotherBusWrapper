using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

internal class T12TopicWithoutConnectionStringOrNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 12;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders").Configure(options => options.TopicName = scope.GetTopicName("orders"));
    }
}
