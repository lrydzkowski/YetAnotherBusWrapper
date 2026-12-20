using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with ConnectionString and an AdministrationCredential but no FullyQualifiedNamespace.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' requires FullyQualifiedNamespace when
// AdministrationCredential is set.
internal class T21QueueWithAdministrationCredentialWithoutNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 21;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
