using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Errors;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class ErrorHandlerTests
{
    private static async Task<(int Status, string Body)> RunAsync(Exception ex)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await new ErrorHandler(NullLogger<ErrorHandler>.Instance).TryHandleAsync(context, ex, CancellationToken.None);

        context.Response.Body.Position = 0;
        return (context.Response.StatusCode, await new StreamReader(context.Response.Body).ReadToEndAsync());
    }

    public static TheoryData<Exception, int> DomainErrors => new()
    {
        { new CubeNotFoundException(), StatusCodes.Status404NotFound },
        { new SessionNotFoundException(), StatusCodes.Status404NotFound },
        { new TimeNotFoundException(), StatusCodes.Status404NotFound },
        { new PenaltyLockedException(), StatusCodes.Status409Conflict },
        { new ProfileRequiredException(), StatusCodes.Status403Forbidden },
        { new ProfileExistsException(), StatusCodes.Status409Conflict },
        { new InvalidCubeException("name is required", ErrorFields.Name), StatusCodes.Status400BadRequest },
        { new InvalidColorException("Base color red is not valid", ErrorFields.BaseColor), StatusCodes.Status400BadRequest }
    };
    
    [Theory]
    [MemberData(nameof(DomainErrors))]
    public async Task Each_domain_error_has_its_status(Exception ex, int expected)
    {
        var (status, body) = await RunAsync(ex);

        Assert.Equal(expected, status);
        Assert.Equal(expected, JsonElement.Parse(body).GetProperty("statusCode").GetInt32());
    }

    [Fact]
    public async Task Domain_error_with_field_has_details()
    {
        var (status, body) = await RunAsync(new InvalidTimeException("solution is not in strict WCA notation",
            ErrorFields.Solution, ErrorReasons.Solution));

        Assert.Equal(StatusCodes.Status400BadRequest, status);
        var detail = JsonElement.Parse(body).GetProperty("details")[0];
        Assert.Equal(("INVALID_TIME", "solution", "solution"),
            (detail.GetProperty("code").GetString(), detail.GetProperty("field").GetString(), detail.GetProperty("reason").GetString()));
    }

    [Fact]
    public async Task Domain_error_without_field_and_unreadable_body_have_no_details()
    {
        var (status, body) = await RunAsync(new TimeNotFoundException());
        Assert.Equal(StatusCodes.Status404NotFound, status);
        Assert.False(JsonElement.Parse(body).TryGetProperty("details", out _));

        (status, body) = await RunAsync(new BadHttpRequestException("Failed to read parameter from the request body as JSON."));
        Assert.Equal(StatusCodes.Status400BadRequest, status);
        Assert.Equal("BAD_REQUEST", JsonElement.Parse(body).GetProperty("code").GetString());
        Assert.False(JsonElement.Parse(body).TryGetProperty("details", out _));
    }

    [Theory]
    [InlineData(StatusCodes.Status413PayloadTooLarge, "PAYLOAD_TOO_LARGE")]
    [InlineData(StatusCodes.Status415UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE")]
    public async Task Bad_request_keeps_its_status(int expected, string code)
    {
        var (status, body) = await RunAsync(new BadHttpRequestException("Bad request", expected));

        Assert.Equal(expected, status);
        Assert.Equal(code, JsonElement.Parse(body).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Unique_index_violation_is_CONFLICT()
    {
        var (status, body) = await RunAsync(new DbUpdateException("Save failed",
            new PostgresException("duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation)));

        Assert.Equal(StatusCodes.Status409Conflict, status);
        Assert.Equal("CONFLICT", JsonElement.Parse(body).GetProperty("code").GetString());
    }

    [Fact]
    public async Task A_500_does_not_return_the_exception_message()
    {
        var (status, body) = await RunAsync(new InvalidOperationException("Host=db;Database=secret"));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("secret", body);
        Assert.False(JsonElement.Parse(body).TryGetProperty("details", out _));
    }
}