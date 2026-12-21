using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SpeedCubeTimerAPI.Contracts;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Infrastructure;

namespace SpeedCubeTimerAPI.Errors;

public sealed class ErrorHandler(ILogger<ErrorHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var status = exception switch
        {
           CubeNotFoundException or SessionNotFoundException or TimeNotFoundException => StatusCodes.Status404NotFound,
           PenaltyLockedException or ProfileExistsException => StatusCodes.Status409Conflict,
           ProfileRequiredException => StatusCodes.Status403Forbidden,
           DomainException => StatusCodes.Status400BadRequest,
           // Unreadable body, wrong content type or body too large only shown in Development, elsewhere the answers come without a body and WriteEmptyStatusAsync writes it
           BadHttpRequestException bad => bad.StatusCode,
           // If two request try to create the same thing at once, the unique index lets only one through
           DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } => StatusCodes.Status409Conflict,
           _ => StatusCodes.Status500InternalServerError
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled error in {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        var response = exception is DomainException domain
            ? new ErrorResponse(domain.ErrorCode, domain.Message, status, DetailsOf(domain))
            : ResponseFor(status);
        
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(response, JsonDefaults.Options, ct);

        return true;
    }

    /// <summary>
    /// The errors that the framework leaves without a body get the same format as the rest of the errors
    /// </summary>
    public static Task WriteEmptyStatusAsync(StatusCodeContext context) =>
        context.HttpContext.Response.WriteAsJsonAsync(ResponseFor(context.HttpContext.Response.StatusCode), JsonDefaults.Options);
    
    // Only when the failing field or the reason is known
    private static IReadOnlyList<ErrorDetailDto>? DetailsOf(DomainException domain)
        => domain.Field is null && domain.Reason is null ? null : [new ErrorDetailDto(domain.ErrorCode, domain.Field, domain.Reason)];

    private static ErrorResponse ResponseFor(int status)
        => new(CodeForStatus(status), ReasonPhrases.GetReasonPhrase(status), status);

    private static string CodeForStatus(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "BAD_REQUEST",
        StatusCodes.Status401Unauthorized => "UNAUTHORIZED",
        StatusCodes.Status403Forbidden => "FORBIDDEN",
        StatusCodes.Status404NotFound => "NOT_FOUND",
        StatusCodes.Status405MethodNotAllowed => "METHOD_NOT_ALLOWED",
        StatusCodes.Status409Conflict => "CONFLICT",
        StatusCodes.Status413PayloadTooLarge => "PAYLOAD_TOO_LARGE",
        StatusCodes.Status415UnsupportedMediaType => "UNSUPPORTED_MEDIA_TYPE",
        >= StatusCodes.Status500InternalServerError => "INTERNAL_ERROR",
        _ => "HTTP_ERROR"
    };
}