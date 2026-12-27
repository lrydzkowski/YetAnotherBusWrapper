using YetAnotherBusWrapper.LoadTests.Common.Diagnostics;
using YetAnotherBusWrapper.LoadTests.Common.ServiceBus;
using YetAnotherBusWrapper.LoadTests.Common.Telemetry;
using YetAnotherBusWrapper.LoadTests.SenderApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddTelemetry("sender-api");
builder.AddTestSenders();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddProblemDetails();
builder.Services.AddValidation();

WebApplication app = builder.Build();
app.UseExceptionHandler();
app.MapOperationalEndpoints();
app.MapSendMessageEndpoints();
app.Run();
