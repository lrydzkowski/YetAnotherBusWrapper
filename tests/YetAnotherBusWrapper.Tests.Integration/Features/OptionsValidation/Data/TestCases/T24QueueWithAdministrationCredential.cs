using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with FullyQualifiedNamespace, Credential, and AdministrationCredential.
// Expect: Host starts without errors because AdministrationCredential is valid together with FullyQualifiedNamespace.
internal class T24QueueWithAdministrationCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 24;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
