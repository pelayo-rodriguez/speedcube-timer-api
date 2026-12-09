using Microsoft.AspNetCore.Http.HttpResults;
using SpeedCubeTimerAPI.Contracts;
using SpeedCubeTimerAPI.Contracts.Time;
using SpeedCubeTimerAPI.Mappings;
using SpeedCubeTimerAPI.Service.Times;

namespace SpeedCubeTimerAPI.Endpoints;

public static class TimeEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapTimeEndpoints()
        {
            var sessionTimes = app.MapGroup("/sessions/{sessionId:guid}/times");
            sessionTimes.MapPost("", CreateTime).Produces<ErrorResponse>(StatusCodes.Status404NotFound).Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
            sessionTimes.MapGet("", ListTimes).Produces<ErrorResponse>(StatusCodes.Status404NotFound);

            var times = app.MapGroup("/times");
            times.MapGet("/{id:guid}", GetTime).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            times.MapPatch("/{id:guid}/penalty", ChangePenalty).Produces<ErrorResponse>(StatusCodes.Status404NotFound).Produces<ErrorResponse>(StatusCodes.Status400BadRequest).Produces<ErrorResponse>(StatusCodes.Status409Conflict);
            times.MapPatch("/{id:guid}/session", ChangeSession).Produces<ErrorResponse>(StatusCodes.Status400BadRequest).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            times.MapPatch("/{id:guid}/result",  ChangeResult).Produces<ErrorResponse>(StatusCodes.Status404NotFound).Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
            times.MapPatch("/{id:guid}/comment",  ChangeComment).Produces<ErrorResponse>(StatusCodes.Status404NotFound).Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
            times.MapDelete("/{id:guid}", DeleteTime).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
        }
    }
    
    private static async Task<Created<TimeResponse>> CreateTime(Guid sessionId, TimeCreateRequest request,
        TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.CreateAsync(sessionId, request, ct);
        return TypedResults.Created($"{ApiRoutes.Prefix}/times/{time.Id}", time.ToResponse());
    }

    private static async Task<Ok<List<TimeResponse>>> ListTimes(Guid sessionId, TimeService timeService,
        CancellationToken ct)
    {
        var times = await timeService.ListAsync(sessionId, ct);
        return TypedResults.Ok(times.Select(time => time.ToResponse()).ToList());
    }

    private static async Task<Ok<TimeResponse>> GetTime(Guid id, TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.GetAsync(id, ct);
        return TypedResults.Ok(time.ToResponse());
    }

    private static async Task<Ok<TimeResponse>> ChangePenalty(Guid id, PenaltyUpdateRequest request,
        TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.ChangePenaltyAsync(id, request, ct);
        return TypedResults.Ok(time.ToResponse());
    }

    private static async Task<Ok<TimeResponse>> ChangeSession(Guid id, TimeSessionUpdateRequest request,
        TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.ChangeSessionAsync(id, request, ct);
        return TypedResults.Ok(time.ToResponse());
    }

    private static async Task<Ok<TimeResponse>> ChangeResult(Guid id, ResultUpdateRequest request,
        TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.ChangeResultAsync(id, request, ct);
        return TypedResults.Ok(time.ToResponse());
    }

    private static async Task<Ok<TimeResponse>> ChangeComment(Guid id, CommentUpdateRequest request,
        TimeService timeService, CancellationToken ct)
    {
        var time = await timeService.ChangeCommentAsync(id, request, ct);
        return TypedResults.Ok(time.ToResponse());
    }

    private static async Task<NoContent> DeleteTime(Guid id, TimeService timeService, CancellationToken ct)
    {
        await timeService.DeleteAsync(id, ct);
        return TypedResults.NoContent();
    }
}