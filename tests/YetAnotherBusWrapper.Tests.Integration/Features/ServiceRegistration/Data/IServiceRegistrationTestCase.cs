using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data;

public interface IServiceRegistrationTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    IReadOnlyList<OrderPlaced> Orders { get; }
    IReadOnlyList<ReportGenerated> Reports { get; }
    void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities);
    void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities);
}
