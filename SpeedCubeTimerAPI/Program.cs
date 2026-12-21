using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Endpoints;
using SpeedCubeTimerAPI.Errors;
using SpeedCubeTimerAPI.Extensions;
using SpeedCubeTimerAPI.Infrastructure;
using SpeedCubeTimerAPI.Repository.Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.Services.AddSpeedCubeTimerApi(builder.Configuration.GetConnectionString("SpeedCube") ?? throw new InvalidOperationException("Missing connection string ConnectionStrings:SpeedCube"));
builder.Services.AddJwtAuthentication(builder.Configuration.GetSection("Auth"), !builder.Environment.IsDevelopment());

builder.Services.ConfigureHttpJsonOptions(options => JsonDefaults.Apply(options.SerializerOptions));
builder.Services.AddExceptionHandler<ErrorHandler>();
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<OptionalSchemaTransformer>();
    options.AddDocumentTransformer<BearerSecurityTransformer>();
});
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var app = builder.Build();

// In development the DB is migrated on startup
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

// The middleware refuses to start without a path or a fallback
app.UseExceptionHandler(_ => { });
// Errors without a body in the {code, message, statusCode} format
app.UseStatusCodePages(ErrorHandler.WriteEmptyStatusAsync);

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks(ApiRoutes.Health).ShortCircuit();

var v1 = app.MapGroup(ApiRoutes.Prefix);
v1.RequireAuthorization(policy => policy.RequireClaim("sub"));
v1.MapUserEndpoints();
v1.MapCubeEndpoints();
v1.MapSessionEndpoints();
v1.MapTimeEndpoints();

app.Run();
