using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with a Credential but no FullyQualifiedNamespace.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' requires FullyQualifiedNamespace when
// Credential is set.
internal class T20QueueWithCredentialWithoutNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 20;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.Credential = Substitute.For<TokenCredential>();
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
