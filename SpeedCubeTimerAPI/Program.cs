using SpeedCubeTimerAPI.Errors;
using SpeedCubeTimerAPI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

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

app.Run();
