using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers namespace 'billing' with ConnectionString, FullyQualifiedNamespace, Credential, and both administration
// settings, and two queues that use it.
// Expect: Host start fails with one OptionsValidationException that names namespace 'billing' in every authentication
// error and reports each error once.
internal class T37NamespaceWithInvalidAuthentication : IOptionsValidationTestCase
{
    public int TestCaseId => 37;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.FullyQualifiedNamespace = "https://options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("invoices"));
            }
        );
        builder.AddQueue<OrderPlaced>(
            "payments",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("payments"));
            }
        );
    }
}
