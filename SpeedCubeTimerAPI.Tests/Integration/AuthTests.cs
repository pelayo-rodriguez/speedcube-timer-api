using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using SpeedCubeTimerAPI.Tests.Support;
using static SpeedCubeTimerAPI.Tests.Support.HttpAssert;

namespace SpeedCubeTimerAPI.Tests.Integration;

/// <summary>
/// A rejected token never reaches the database, so there is none here
/// </summary>
public sealed class AuthTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = TestApi.Factory("Host=unused");

    public void Dispose() => _factory.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static TheoryData<string, string> RejectedTokens => new()
    {
        { "expired", TestTokens.Create(expiresIn: TimeSpan.FromMinutes(-10)) },
        { "wrong audience", TestTokens.Create(audience: "another-api") },
        { "wrong issuer", TestTokens.Create(issuer: "https://another-issuer.test") },
        { "signed with another key", TestTokens.Create(key: TestTokens.NewKey()) },
        { "not a token", "abc" }
    };

    [Theory]
    [MemberData(nameof(RejectedTokens))]
    public async Task Rejected_token_is_UNAUTHORIZED(string _, string token) =>
        await AssertErrorAsync(await _factory.CreateClientWith(token).GetAsync("/v1/cubes", Ct),
            HttpStatusCode.Unauthorized, "UNAUTHORIZED");

    [Fact]
    public async Task Missing_token_is_UNAUTHORIZED_and_asks_for_a_bearer_token()
    {
        var response = await _factory.CreateClient().GetAsync("/v1/cubes", Ct);

        await AssertErrorAsync(response, HttpStatusCode.Unauthorized, "UNAUTHORIZED");
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.Single().Scheme);
    }

    [Fact]
    public async Task Token_without_sub_is_FORBIDDEN() =>
        await AssertErrorAsync(await _factory.CreateClientWith(TestTokens.Create(subject: null)).GetAsync("/v1/cubes", Ct),
            HttpStatusCode.Forbidden, "FORBIDDEN");

    [Fact]
    public void Every_v1_endpoint_requires_a_token()
    {
        var endpoints = _factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.StartsWith("/v1"))
            .ToList();

        Assert.NotEmpty(endpoints);
        Assert.All(endpoints, e => Assert.NotNull(e.Metadata.GetMetadata<AuthorizationPolicy>()));
    }
}
