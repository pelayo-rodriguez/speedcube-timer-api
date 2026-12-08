using SpeedCubeTimerAPI.Endpoints;
using SpeedCubeTimerAPI.Errors;
using SpeedCubeTimerAPI.Extensions;
using SpeedCubeTimerAPI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSpeedCubeTimerApi(builder.Configuration.GetConnectionString("SpeedCube") ?? throw new InvalidOperationException("Missing connection string ConnectionStrings:SpeedCube"));

builder.Services.ConfigureHttpJsonOptions(options => JsonDefaults.Apply(options.SerializerOptions));
builder.Services.AddExceptionHandler<ErrorHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

// The middleware refuses to start without a path or a fallback
app.UseExceptionHandler(_ => { });
// Errors without a body in the {code, message, statusCode} format
app.UseStatusCodePages(ErrorHandler.WriteEmptyStatusAsync);

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

var v1 = app.MapGroup(ApiRoutes.Prefix);
v1.MapCubeEndpoints();

app.Run();
