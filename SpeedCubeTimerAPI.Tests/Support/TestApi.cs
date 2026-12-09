using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SpeedCubeTimerAPI.Tests.Support;

/// <summary>
/// The testing environment so appsettings.Development.json is not read and nothing is migrated on startup
/// </summary>
public static class TestApi
{
    public static WebApplicationFactory<Program> Factory(string connectionString) 
        => new WebApplicationFactory<Program>().WithWebHostBuilder(builder 
            => builder.UseEnvironment("Testing")
                .UseSetting("ConnectionStrings:SpeedCube", connectionString));
}