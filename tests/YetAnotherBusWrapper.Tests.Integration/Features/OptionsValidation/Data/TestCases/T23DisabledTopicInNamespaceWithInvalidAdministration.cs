using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with both AdministrationConnectionString and AdministrationCredential set, and a
// disabled topic that uses it.
// Expect: Host starts without errors because a namespace without enabled entities skips administration settings
// validation.
internal class T23DisabledTopicInNamespaceWithInvalidAdministration : IOptionsValidationTestCase
{
    public int TestCaseId => 23;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic => topic.Options.Configure(options => options.Enabled = false)
        );
    }
}
