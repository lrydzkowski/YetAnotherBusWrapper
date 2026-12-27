using YetAnotherBusWrapper.LoadTests.Common.Consumers;
using YetAnotherBusWrapper.LoadTests.Common.Diagnostics;
using YetAnotherBusWrapper.LoadTests.Common.ServiceBus;
using YetAnotherBusWrapper.LoadTests.Common.Telemetry;
using YetAnotherBusWrapper.LoadTests.TopicConsumerApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddTelemetry("topic-consumer-api");
builder.AddReceivedMessageRecorder();
builder.AddTestTopicConsumer<TopicTestMessageConsumer>();

WebApplication app = builder.Build();
app.MapOperationalEndpoints();
app.MapReceivedMessageCountEndpoint();
app.Run();
