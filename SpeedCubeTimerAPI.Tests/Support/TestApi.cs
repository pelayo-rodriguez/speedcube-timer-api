using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace SpeedCubeTimerAPI.Tests.Support;

/// <summary>
/// The testing environment so appsettings.Development.json is not read and nothing is migrated on startup
/// </summary>
public static class TestApi
{
    public static WebApplicationFactory<Program> Factory(string connectionString) 
        => new WebApplicationFactory<Program>().WithWebHostBuilder(builder 
            => builder.UseEnvironment("Testing")
                .UseSetting("ConnectionStrings:SpeedCube", connectionString)
                .UseSetting("Auth:Authority", TestTokens.Issuer)
                .UseSetting("Auth:Audience", TestTokens.Audience)
                // The provider's metadata, given here instead of downloaded. The validation is the real one
                .ConfigureTestServices(services => services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme,
                    options => options.Configuration = new OpenIdConnectConfiguration
                    {
                        Issuer = TestTokens.Issuer,
                        SigningKeys = { TestTokens.Key }
                    })));

    extension(WebApplicationFactory<Program> factory)
    {
        public HttpClient CreateClientFor(string subject) => factory.CreateClientWith(TestTokens.Create(subject));

        public HttpClient CreateClientWith(string token)
        {
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }
    }
}
