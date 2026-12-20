using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue and a topic that read their Credential from a TokenCredential registered in the service collection,
// with a FullyQualifiedNamespace.
// Expect: Host starts without errors because the credential resolved from the registered service passes validation.
internal class T18CredentialFromRegisteredService : IOptionsValidationTestCase
{
    private const string FullyQualifiedNamespace = "options-validation.invalid";

    public int TestCaseId => 18;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.Services.AddSingleton(Substitute.For<TokenCredential>());
        builder.AddQueue<OrderPlaced>("orders")
            .Configure<TokenCredential>(
                (options, credential) =>
                {
                    options.FullyQualifiedNamespace = FullyQualifiedNamespace;
                    options.Credential = credential;
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
        builder.AddTopic<ReportGenerated>("reports")
            .Configure<TokenCredential>(
                (options, credential) =>
                {
                    options.FullyQualifiedNamespace = FullyQualifiedNamespace;
                    options.Credential = credential;
                    options.TopicName = scope.GetTopicName("reports");
                }
            );
    }
}
