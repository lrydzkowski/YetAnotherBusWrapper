using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

internal class T21QueueWithAdministrationCredentialWithoutNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 21;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationCredential = Substitute.For<TokenCredential>();
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
