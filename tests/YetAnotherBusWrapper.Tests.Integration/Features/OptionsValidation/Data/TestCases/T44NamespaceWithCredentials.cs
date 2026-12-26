using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers namespace 'billing' with FullyQualifiedNamespace, Credential, and AdministrationCredential after the queue
// that uses it.
// Expect: Host starts without errors.
internal class T44NamespaceWithCredentials : IOptionsValidationTestCase
{
    public int TestCaseId => 44;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("invoices"));
            }
        );
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
    }
}
