using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue, a topic, and a subscription without entity names in the options. Their logical names contain
// spaces.
// Expect: Host start fails with an OptionsValidationException for each entity that says the name comes from the logical
// name and names the option that overrides it.
internal class T57InvalidDefaultNames : IOptionsValidationTestCase
{
    public int TestCaseId => 57;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>("new orders");
        builder.AddTopic<OrderPlaced>("order events");
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic => topic.AddSubscription<RecordingConsumer<ReportGenerated>>("report archive")
        );
    }
}
