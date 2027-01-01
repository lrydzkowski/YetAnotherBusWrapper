using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue that is created on startup and deleted on shutdown, and a send-only topic whose logical entity name
// "___" has no letters or digits.
// Expect: Host start fails with OptionsValidationException saying that the logical entity name used as TopicName must
// start and end with a letter or digit, and no entity is created or deleted.
internal class T07SendOnlyTopicWithoutLettersOrDigits : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 7;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("orders"),
            queue => queue.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddTopic<OrderPlaced>("___");
    }

    public IReadOnlyList<DefaultEntityNamesOrder> GetConsumedOrders(TestCaseScope scope)
    {
        return [];
    }
}
