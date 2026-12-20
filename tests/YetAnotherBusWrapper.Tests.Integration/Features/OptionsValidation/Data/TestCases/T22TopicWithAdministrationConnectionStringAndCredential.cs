using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic that uses FullyQualifiedNamespace and Credential and sets both AdministrationConnectionString and
// AdministrationCredential.
// Expect: Host start fails with OptionsValidationException saying only one of AdministrationConnectionString and
// AdministrationCredential can be set.
internal class T22TopicWithAdministrationConnectionStringAndCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 22;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<ReportGenerated>("reports")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                    options.TopicName = scope.GetTopicName("reports");
                }
            );
    }
}
