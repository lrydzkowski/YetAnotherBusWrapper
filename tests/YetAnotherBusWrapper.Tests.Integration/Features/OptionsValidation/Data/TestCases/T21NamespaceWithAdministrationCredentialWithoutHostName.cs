using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with ConnectionString and an AdministrationCredential but no FullyQualifiedNamespace,
// and a queue that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace requires
// FullyQualifiedNamespace when AdministrationCredential is set.
internal class T21NamespaceWithAdministrationCredentialWithoutHostName : IOptionsValidationTestCase
{
    public int TestCaseId => 21;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
