using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

internal class T23DisabledTopicWithInvalidAdministrationSettings : IOptionsValidationTestCase
{
    public int TestCaseId => 23;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<ReportGenerated>("reports")
            .Configure(
                options =>
                {
                    options.Enabled = false;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                }
            );
    }
}
