using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with FullyQualifiedNamespace, Credential, and both AdministrationConnectionString and
// AdministrationCredential, and a topic that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace can set only one of
// AdministrationConnectionString and AdministrationCredential.
internal class T22NamespaceWithAdministrationConnectionStringAndCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 22;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "options-validation.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("reports"))
        );
    }
}
