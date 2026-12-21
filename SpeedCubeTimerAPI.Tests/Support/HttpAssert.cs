using System.Net;
using System.Text.Json;

namespace SpeedCubeTimerAPI.Tests.Support;

public static class HttpAssert
{
    public static async Task<JsonElement> JsonOf(HttpResponseMessage response) 
        => JsonElement.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

    public static async Task<JsonElement> AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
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
}
