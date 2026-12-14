using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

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
