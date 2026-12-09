using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SpeedCubeTimerAPI.Tests.Support;

namespace SpeedCubeTimerAPI.Tests.Integration;

public sealed class HttpTests(PostgresFixture pg) : IClassFixture<PostgresFixture>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = TestApi.Factory(pg.ConnectionString);
    private HttpClient Client() => _factory.CreateClient();
    
    public void Dispose() => _factory.Dispose();
    
    private static async Task<JsonElement> JsonOf(HttpResponseMessage response) 
        => JsonDocument.Parse(await response.Content.ReadAsStringAsync(Ct)).RootElement;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    
    private static async Task<JsonElement> AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var body = await JsonOf(response);
        // Details only when the failing field is known
        Assert.Equal(["code", "message", "statusCode"], body.EnumerateObject().Select(p => p.Name).Where(n => n != "details"));
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.Equal((int)status, body.GetProperty("statusCode").GetInt32());
        return body;
    }

    private static async Task AssertFieldAsync(HttpResponseMessage response, string code, string field, string? reason = null)
    {
        var body = await AssertErrorAsync(response, HttpStatusCode.BadRequest, code);
        var detail = body.GetProperty("details")[0];
        Assert.Equal(field, detail.GetProperty("field").GetString());
        Assert.Equal(reason, detail.TryGetProperty("reason", out var r) ? r.GetString() : null);
    }

    private static async Task<JsonElement> CreatedAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await JsonOf(response);
    }

    private static Task<HttpResponseMessage> PatchAsync(HttpClient client, string url, object body) =>
        client.PatchAsJsonAsync(url, body, Ct);

    private static async Task<Guid> NewCubeAsync(HttpClient client, string cubeType = "threeByThree") =>
        (await CreatedAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu", cubeType })))
        .GetProperty("id").GetGuid();

    private static async Task<Guid> NewSessionAsync(HttpClient client, Guid cubeId, string? sessionEvent = null) =>
        (await CreatedAsync(await client.PostAsJsonAsync($"/v1/cubes/{cubeId}/sessions",
            new { name = "Session", @event = sessionEvent })))
        .GetProperty("id").GetGuid();

    private static async Task<JsonElement> NewTimeAsync(HttpClient client, Guid sessionId, long? raw = 9000,
        string penalty = "none", string inspectionPenalty = "none") =>
        await CreatedAsync(await client.PostAsJsonAsync($"/v1/sessions/{sessionId}/times",
            new { rawMilliseconds = raw, penalty, inspectionPenalty, scrambleMovements = "R U R' U'" }));

    [Fact]
    public async Task Health_answers_without_prefix()
    {
        var client = Client();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health", Ct)).StatusCode);
        await AssertErrorAsync(await client.GetAsync("/v1/health", Ct), HttpStatusCode.NotFound, "NOT_FOUND");
    }

    [Fact]
    public async Task Unknown_route_invalid_guid_and_wrong_method_return_the_error_format()
    {
        var client = Client();

        await AssertErrorAsync(await client.GetAsync("/missing", Ct), HttpStatusCode.NotFound, "NOT_FOUND");
        await AssertErrorAsync(await client.GetAsync("/v1/cubes/not-a-guid", Ct), HttpStatusCode.NotFound, "NOT_FOUND");
        await AssertErrorAsync(await client.DeleteAsync("/v1/cubes", Ct), HttpStatusCode.MethodNotAllowed, "METHOD_NOT_ALLOWED");

        // Domain errors carry their own code
        await AssertErrorAsync(await client.GetAsync($"/v1/cubes/{Guid.NewGuid()}", Ct), HttpStatusCode.NotFound, "CUBE_NOT_FOUND");
        await AssertErrorAsync(await client.GetAsync($"/v1/sessions/{Guid.NewGuid()}/times", Ct), HttpStatusCode.NotFound, "SESSION_NOT_FOUND");
        await AssertErrorAsync(await client.GetAsync($"/v1/times/{Guid.NewGuid()}", Ct), HttpStatusCode.NotFound, "TIME_NOT_FOUND");
    }

    [Fact]
    public async Task Malformed_JSON_or_unknown_enum_is_BAD_REQUEST_without_details()
    {
        var client = Client();

        var broken = await client.PostAsync("/v1/cubes", new StringContent("{\"name\":", Encoding.UTF8, "application/json"), Ct);
        var body = await AssertErrorAsync(broken, HttpStatusCode.BadRequest, "BAD_REQUEST");
        Assert.False(body.TryGetProperty("details", out _));

        body = await AssertErrorAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu", cubeType = "eightByEight" }, Ct),
            HttpStatusCode.BadRequest, "BAD_REQUEST");
        Assert.False(body.TryGetProperty("details", out _));
    }

    [Fact]
    public async Task Enum_as_a_number_is_BAD_REQUEST()
    {
        var client = Client();

        var body = await AssertErrorAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu", cubeType = 1 }, Ct),
            HttpStatusCode.BadRequest, "BAD_REQUEST");
        Assert.False(body.TryGetProperty("details", out _));
    }

    [Fact]
    public async Task Missing_body_or_wrong_content_type_return_the_error_format()
    {
        var client = Client();

        await AssertErrorAsync(await client.PostAsync("/v1/cubes", new StringContent("", Encoding.UTF8, "application/json"), Ct),
            HttpStatusCode.BadRequest, "BAD_REQUEST");
        await AssertErrorAsync(await client.PostAsync("/v1/cubes", new StringContent("name=Moyu", Encoding.UTF8, "text/plain"), Ct),
            HttpStatusCode.UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE");
    }

    [Fact]
    public async Task Cube_session_and_time_have_their_fields_in_order()
    {
        var client = Client();
        var cube = await CreatedAsync(await client.PostAsJsonAsync("/v1/cubes", new
        {
            name = "Moyu", cubeType = "threeByThree", isStickerless = true, isMini = false,
            colorScheme = new[] { "#FFFFFF", "#FFD500", "#009B48", "#0046AD", "#B71234", "#FF5800" }, baseColor = "#000000"
        }, Ct));
        var cubeId = cube.GetProperty("id").GetGuid();

        Assert.Equal(["id", "name", "cubeType", "customType", "isStickerless", "isMini", "colorScheme", "baseColor", "createdAt"],
            cube.EnumerateObject().Select(p => p.Name));
        Assert.Equal(("threeByThree", 6), (cube.GetProperty("cubeType").GetString(), cube.GetProperty("colorScheme").GetArrayLength()));

        var session = await CreatedAsync(await client.PostAsJsonAsync($"/v1/cubes/{cubeId}/sessions",
            new { name = (string?)null, @event = "oneHanded" }, Ct));
        Assert.Equal(["id", "cubeId", "name", "event", "createdAt"], session.EnumerateObject().Select(p => p.Name));
        Assert.Equal("oneHanded", session.GetProperty("event").GetString());

        var time = await NewTimeAsync(client, session.GetProperty("id").GetGuid(), 9000, "plusTwo");
        Assert.Equal(
        [
            "id", "cubeId", "sessionId", "rawMilliseconds", "penalty", "inspectionPenalty", "penaltyLocked",
            "penaltySeconds", "effectiveMilliseconds", "scrambleMovements", "comment", "solution", "multiSolved",
            "multiAttempted", "createdAt"
        ], time.EnumerateObject().Select(p => p.Name));
        Assert.Equal((cubeId, 11000L), (time.GetProperty("cubeId").GetGuid(), time.GetProperty("effectiveMilliseconds").GetInt64()));

        var list = await JsonOf(await client.GetAsync("/v1/cubes", Ct));
        Assert.Contains(list.EnumerateArray(), c => c.GetProperty("id").GetGuid() == cubeId);
        Assert.Equal(1, (await JsonOf(await client.GetAsync($"/v1/cubes/{cubeId}/sessions", Ct))).GetArrayLength());
    }

    [Fact]
    public async Task Created_session_Location_can_be_read()
    {
        var client = Client();
        var cubeId = await NewCubeAsync(client);

        var created = await client.PostAsJsonAsync($"/v1/cubes/{cubeId}/sessions", new { name = "OH", @event = "oneHanded" }, Ct);
        var session = await CreatedAsync(created);

        var read = await JsonOf(await client.GetAsync(created.Headers.Location, Ct));
        Assert.Equal(session.ToString(), read.ToString());

        // Through another cube it does not exist
        await AssertErrorAsync(await client.GetAsync($"/v1/cubes/{await NewCubeAsync(client)}/sessions/{session.GetProperty("id")}", Ct),
            HttpStatusCode.NotFound, "SESSION_NOT_FOUND");
    }

    [Fact]
    public async Task Domain_validations_come_with_code_and_field()
    {
        var client = Client();

        await AssertFieldAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = " ", cubeType = "skewb" }, Ct), "INVALID_CUBE", "name");
        await AssertFieldAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu" }, Ct), "INVALID_CUBE", "cubeType");
        await AssertFieldAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu", cubeType = "skewb", customType = "Ghost" }, Ct),
            "INVALID_CUBE", "customType");
        await AssertFieldAsync(await client.PostAsJsonAsync("/v1/cubes", new { name = "Moyu", cubeType = "skewb", baseColor = "black" }, Ct),
            "INVALID_COLOR", "baseColor");

        var cubeId = await NewCubeAsync(client);
        await AssertFieldAsync(await client.PostAsJsonAsync($"/v1/cubes/{cubeId}/sessions", new { name = "" }, Ct), "INVALID_SESSION", "name");

        var sessionId = await NewSessionAsync(client, cubeId);
        await AssertFieldAsync(await client.PostAsJsonAsync($"/v1/sessions/{sessionId}/times",
            new { rawMilliseconds = 9000, penalty = "none" }, Ct), "INVALID_TIME", "inspectionPenalty");
        await AssertFieldAsync(await client.PostAsJsonAsync($"/v1/sessions/{sessionId}/times",
            new { rawMilliseconds = (long?)null, penalty = "none", inspectionPenalty = "none" }, Ct), "INVALID_TIME", "rawMilliseconds");
        await AssertFieldAsync(await client.PostAsJsonAsync($"/v1/sessions/{sessionId}/times",
            new { rawMilliseconds = 9000, penalty = "none", inspectionPenalty = "none", solution = "R U3" }, Ct),
            "INVALID_TIME", "solution", "solution");

        // Nothing rejected was stored
        Assert.Equal(0, (await JsonOf(await client.GetAsync($"/v1/sessions/{sessionId}/times", Ct))).GetArrayLength());
    }

    [Fact]
    public async Task Editing_a_cube_keeps_absent_fields_and_null_clears()
    {
        var client = Client();
        var created = await CreatedAsync(await client.PostAsJsonAsync("/v1/cubes",
            new { name = "Gan", cubeType = "other", customType = "Ghost", baseColor = "#FFFFFF" }, Ct));
        var cubeId = created.GetProperty("id").GetGuid();

        var renamed = await JsonOf(await PatchAsync(client, $"/v1/cubes/{cubeId}", new { name = "Gan 2", baseColor = (string?)null }));
        Assert.Equal("Gan 2", renamed.GetProperty("name").GetString());
        Assert.Equal("Ghost", renamed.GetProperty("customType").GetString());
        Assert.Equal(JsonValueKind.Null, renamed.GetProperty("baseColor").ValueKind);

        // customType is not allowed with another type: it has to be cleared at the same time
        await AssertFieldAsync(await PatchAsync(client, $"/v1/cubes/{cubeId}", new { cubeType = "skewb" }), "INVALID_CUBE", "customType");
        var skewb = await JsonOf(await PatchAsync(client, $"/v1/cubes/{cubeId}", new { cubeType = "skewb", customType = (string?)null }));
        Assert.Equal(("skewb", JsonValueKind.Null), (skewb.GetProperty("cubeType").GetString(), skewb.GetProperty("customType").ValueKind));
    }

    [Fact]
    public async Task Changing_the_cube_type_clears_events_that_no_longer_fit()
    {
        var client = Client();
        var cubeId = await NewCubeAsync(client);
        var blind = await NewSessionAsync(client, cubeId, "blindfolded");
        var oneHanded = await NewSessionAsync(client, cubeId, "oneHanded");

        Assert.Equal(HttpStatusCode.OK, (await PatchAsync(client, $"/v1/cubes/{cubeId}", new { cubeType = "fourByFour" })).StatusCode);

        var sessions = (await JsonOf(await client.GetAsync($"/v1/cubes/{cubeId}/sessions", Ct))).EnumerateArray()
            .ToDictionary(s => s.GetProperty("id").GetGuid(), s => s.GetProperty("event").GetString());
        Assert.Equal("blindfolded", sessions[blind]);
        Assert.Null(sessions[oneHanded]);

        // An event that does not fit when editing the session is not an error either
        var edited = await JsonOf(await PatchAsync(client, $"/v1/cubes/{cubeId}/sessions/{blind}", new { @event = "fewestMoves" }));
        Assert.Equal((JsonValueKind.Null, "Session"), (edited.GetProperty("event").ValueKind, edited.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task PlusTwo_can_be_removed_and_inspection_DNF_is_PENALTY_LOCKED()
    {
        var client = Client();
        var sessionId = await NewSessionAsync(client, await NewCubeAsync(client));
        var plusTwo = (await NewTimeAsync(client, sessionId, 12345, "plusTwo", "plusTwo")).GetProperty("id").GetGuid();
        var dnf = await NewTimeAsync(client, sessionId, 12345, "none", "dnf");
        Assert.Equal(("dnf", true), (dnf.GetProperty("penalty").GetString(), dnf.GetProperty("penaltyLocked").GetBoolean()));
        var dnfId = dnf.GetProperty("id").GetGuid();

        var removed = await JsonOf(await PatchAsync(client, $"/v1/times/{plusTwo}/penalty", new { penalty = "none" }));
        Assert.Equal(12345, removed.GetProperty("effectiveMilliseconds").GetInt64());

        await AssertErrorAsync(await PatchAsync(client, $"/v1/times/{dnfId}/penalty", new { penalty = "none" }),
            HttpStatusCode.Conflict, "PENALTY_LOCKED");
        Assert.Equal(HttpStatusCode.OK, (await PatchAsync(client, $"/v1/times/{dnfId}/penalty", new { penalty = "dnf" })).StatusCode);
        Assert.Equal("dnf", (await JsonOf(await client.GetAsync($"/v1/times/{dnfId}", Ct))).GetProperty("penalty").GetString());
    }

    [Fact]
    public async Task Comment_and_MBLD_result()
    {
        var client = Client();
        var sessionId = await NewSessionAsync(client, await NewCubeAsync(client), "multiBlind");
        var timeId = (await NewTimeAsync(client, sessionId, 3_000_000)).GetProperty("id").GetGuid();

        var commented = await JsonOf(await PatchAsync(client, $"/v1/times/{timeId}/comment", new { comment = "PB" }));
        Assert.Equal("PB", commented.GetProperty("comment").GetString());
        await AssertFieldAsync(await PatchAsync(client, $"/v1/times/{timeId}/comment", new { comment = "" }), "INVALID_TIME", "comment");

        var result = await JsonOf(await PatchAsync(client, $"/v1/times/{timeId}/result", new { multiSolved = 3, multiAttempted = 4 }));
        Assert.Equal((3, 4), (result.GetProperty("multiSolved").GetInt32(), result.GetProperty("multiAttempted").GetInt32()));
        await AssertFieldAsync(await PatchAsync(client, $"/v1/times/{timeId}/result", new { multiSolved = 2 }),
            "INVALID_TIME", "multiAttempted", "multiBlind");

        var withSeconds = await JsonOf(await PatchAsync(client, $"/v1/times/{timeId}/penalty", new { penalty = "none", penaltySeconds = 4 }));
        Assert.Equal(3_004_000, withSeconds.GetProperty("effectiveMilliseconds").GetInt64());
        Assert.Equal("PB", withSeconds.GetProperty("comment").GetString());
    }

    [Fact]
    public async Task Time_moves_only_to_another_session_of_its_cube()
    {
        var client = Client();
        var cubeId = await NewCubeAsync(client);
        var from = await NewSessionAsync(client, cubeId);
        var to = await NewSessionAsync(client, cubeId);
        var other = await NewSessionAsync(client, await NewCubeAsync(client));
        var timeId = (await NewTimeAsync(client, from)).GetProperty("id").GetGuid();

        var moved = await JsonOf(await PatchAsync(client, $"/v1/times/{timeId}/session", new { sessionId = to }));
        Assert.Equal(to, moved.GetProperty("sessionId").GetGuid());

        await AssertErrorAsync(await PatchAsync(client, $"/v1/times/{timeId}/session", new { sessionId = other }),
            HttpStatusCode.NotFound, "SESSION_NOT_FOUND");
        await AssertFieldAsync(await PatchAsync(client, $"/v1/times/{timeId}/session", new { sessionId = (Guid?)null }),
            "INVALID_TIME", "sessionId");

        Assert.Equal(0, (await JsonOf(await client.GetAsync($"/v1/sessions/{from}/times", Ct))).GetArrayLength());
        Assert.Equal(1, (await JsonOf(await client.GetAsync($"/v1/sessions/{to}/times", Ct))).GetArrayLength());
    }

    [Fact]
    public async Task Deleting_a_cube_or_session_deletes_what_hangs_from_it()
    {
        var client = Client();
        var cubeId = await NewCubeAsync(client);
        var kept = await NewSessionAsync(client, cubeId);
        var removed = await NewSessionAsync(client, cubeId);
        var keptTime = (await NewTimeAsync(client, kept)).GetProperty("id").GetGuid();
        var removedTime = (await NewTimeAsync(client, removed)).GetProperty("id").GetGuid();

        // A session of another cube is not deleted through this route
        await AssertErrorAsync(await client.DeleteAsync($"/v1/cubes/{await NewCubeAsync(client)}/sessions/{kept}", Ct),
            HttpStatusCode.NotFound, "SESSION_NOT_FOUND");

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/v1/cubes/{cubeId}/sessions/{removed}", Ct)).StatusCode);
        await AssertErrorAsync(await client.GetAsync($"/v1/times/{removedTime}", Ct), HttpStatusCode.NotFound, "TIME_NOT_FOUND");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/v1/times/{keptTime}", Ct)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/v1/cubes/{cubeId}", Ct)).StatusCode);
        await AssertErrorAsync(await client.GetAsync($"/v1/cubes/{cubeId}", Ct), HttpStatusCode.NotFound, "CUBE_NOT_FOUND");
        await AssertErrorAsync(await client.GetAsync($"/v1/sessions/{kept}/times", Ct), HttpStatusCode.NotFound, "SESSION_NOT_FOUND");
        await AssertErrorAsync(await client.GetAsync($"/v1/times/{keptTime}", Ct), HttpStatusCode.NotFound, "TIME_NOT_FOUND");
    }

    [Fact]
    public async Task Delete_time()
    {
        var client = Client();
        var timeId = (await NewTimeAsync(client, await NewSessionAsync(client, await NewCubeAsync(client)))).GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/v1/times/{timeId}", Ct)).StatusCode);
        await AssertErrorAsync(await client.DeleteAsync($"/v1/times/{timeId}", Ct), HttpStatusCode.NotFound, "TIME_NOT_FOUND");
    }
}