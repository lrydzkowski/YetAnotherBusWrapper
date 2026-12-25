using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Configures SubscriptionOptions named 'orders/archive' without registering a consumer for that subscription, and
// validates them on start without a SubscriptionName.
// Expect: Host start fails with OptionsValidationException saying subscription 'orders/archive' requires
// SubscriptionName.
internal class T31SubscriptionOptionsWithoutConsumer : IOptionsValidationTestCase
{
    public int TestCaseId => 31;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.Services.AddOptions<SubscriptionOptions>("orders/archive").ValidateOnStart();
    }
}
