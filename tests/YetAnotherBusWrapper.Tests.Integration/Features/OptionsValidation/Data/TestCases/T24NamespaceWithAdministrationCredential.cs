using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with FullyQualifiedNamespace, Credential, and AdministrationCredential, and a queue
// that uses it.
// Expect: Host starts without errors because AdministrationCredential is valid together with FullyQualifiedNamespace.
internal class T24NamespaceWithAdministrationCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 24;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
