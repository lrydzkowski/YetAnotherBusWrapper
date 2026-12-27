using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers topics 'orders' and 'reports' in namespace 'billing' with the same TopicName. Both are created on startup.
// Expect: Host start throws InvalidOperationException with the entity kind, both logical entity names, the shared
// entity name and namespace 'billing', and no entity is created.
internal class T11ExplicitTopicNames : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 11;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("shared");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
        builder.AddTopic<ReportGenerated>(
            "reports",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("shared");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
    }
}
