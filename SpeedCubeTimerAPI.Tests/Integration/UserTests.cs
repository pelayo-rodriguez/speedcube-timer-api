using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SpeedCubeTimerAPI.Tests.Support;
using static SpeedCubeTimerAPI.Tests.Support.HttpAssert;

namespace SpeedCubeTimerAPI.Tests.Integration;

/// <summary>
/// Each test uses its own account
/// </summary>
public sealed class UserTests(PostgresFixture pg) : IClassFixture<PostgresFixture>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = TestApi.Factory(pg.ConnectionString);

    public void Dispose() => _factory.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Profile_is_created_once_and_read_back()
    {
        var client = _factory.CreateClientFor("profile");
        await AssertErrorAsync(await client.GetAsync("/v1/me", Ct), HttpStatusCode.Forbidden, "PROFILE_REQUIRED");

        var created = await client.PostAsJsonAsync("/v1/me", new { name = "Feliks" }, Ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var user = await JsonOf(created);
        Assert.Equal(["id", "name", "createdAt"], user.EnumerateObject().Select(p => p.Name));
        Assert.Equal(user.ToString(), (await JsonOf(await client.GetAsync(created.Headers.Location, Ct))).ToString());

        await AssertErrorAsync(await client.PostAsJsonAsync("/v1/me", new { name = "Max" }, Ct), HttpStatusCode.Conflict, "PROFILE_EXISTS");
    }

    [Fact]
    public async Task Profile_without_name_is_INVALID_USER()
    {
        var client = _factory.CreateClientFor("nameless");

        var body = await AssertErrorAsync(await client.PostAsJsonAsync("/v1/me", new { }, Ct), HttpStatusCode.BadRequest, "INVALID_USER");
        Assert.Equal("name", body.GetProperty("details")[0].GetProperty("field").GetString());
    }

    [Fact]
    public async Task Each_account_reads_its_own_profile()
    {
        var alice = _factory.CreateClientFor("alice");
        var bob = _factory.CreateClientFor("bob");

        Assert.Equal(HttpStatusCode.Created, (await alice.PostAsJsonAsync("/v1/me", new { name = "Alice" }, Ct)).StatusCode);

        await AssertErrorAsync(await bob.GetAsync("/v1/me", Ct), HttpStatusCode.Forbidden, "PROFILE_REQUIRED");
        Assert.Equal("Alice", (await JsonOf(await alice.GetAsync("/v1/me", Ct))).GetProperty("name").GetString());
    }
}
