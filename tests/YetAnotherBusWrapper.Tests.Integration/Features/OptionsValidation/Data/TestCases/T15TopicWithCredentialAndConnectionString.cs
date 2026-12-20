using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with both ConnectionString and Credential set.
// Expect: Host start fails with OptionsValidationException saying Credential can't be used with ConnectionString.
internal class T15TopicWithCredentialAndConnectionString : IOptionsValidationTestCase
{
    public int TestCaseId => 15;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.Credential = Substitute.For<TokenCredential>();
                    options.TopicName = scope.GetTopicName("orders");
                }
            );
    }
}
