using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with a FullyQualifiedNamespace and a Credential read from a TokenCredential
// registered in the service collection, and a queue and a topic that use it.
// Expect: Host starts without errors because the credential resolved from the registered service passes validation.
internal class T18CredentialFromRegisteredService : IOptionsValidationTestCase
{
    public int TestCaseId => 18;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.Services.AddSingleton(Substitute.For<TokenCredential>());
        builder.AddNamespace()
            .Configure<TokenCredential>(
                (options, credential) =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = credential;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("reports"))
        );
    }
}
