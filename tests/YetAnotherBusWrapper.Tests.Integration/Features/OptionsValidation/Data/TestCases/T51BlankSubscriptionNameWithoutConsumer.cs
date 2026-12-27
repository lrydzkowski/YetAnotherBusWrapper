using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Configures SubscriptionOptions named 'orders/archive' without registering a consumer for that subscription, and
// validates them on start with a SubscriptionName that is only whitespace.
// Expect: Host start fails with OptionsValidationException saying subscription 'orders/archive' has a blank
// SubscriptionName.
internal class T51BlankSubscriptionNameWithoutConsumer : IOptionsValidationTestCase
{
    public int TestCaseId => 51;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.Services.AddOptions<SubscriptionOptions>("orders/archive")
            .Configure(options => options.SubscriptionName = "  ")
            .ValidateOnStart();
    }
}
