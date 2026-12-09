using Microsoft.AspNetCore.Http.HttpResults;
using SpeedCubeTimerAPI.Contracts;
using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Mappings;
using SpeedCubeTimerAPI.Service.Sessions;

namespace SpeedCubeTimerAPI.Endpoints;

public static class SessionEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapSessionEndpoints()
        {
            var sessions = app.MapGroup("/cubes/{cubeId:guid}/sessions");
            sessions.MapPost("", CreateSession).Produces<ErrorResponse>(StatusCodes.Status400BadRequest).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            sessions.MapGet("", ListSessions).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            sessions.MapGet("/{sessionId:guid}", GetSession).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            sessions.MapPatch("/{sessionId:guid}", UpdateSession).Produces<ErrorResponse>(StatusCodes.Status400BadRequest).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            sessions.MapDelete("/{sessionId:guid}", DeleteSession).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
        }
    }
    
    private static async Task<Created<SessionResponse>> CreateSession(Guid cubeId, SessionCreateRequest request,
        SessionService sessionService, CancellationToken ct)
    {
        var session = await sessionService.CreateAsync(cubeId, request, ct);
        return TypedResults.Created($"{ApiRoutes.Prefix}/cubes/{cubeId}/sessions/{session.Id}", session.ToResponse());
    }

    private static async Task<Ok<List<SessionResponse>>> ListSessions(Guid cubeId, SessionService sessionService, CancellationToken ct)
    {
        var sessions = await sessionService.ListAsync(cubeId, ct);
        return TypedResults.Ok(sessions.Select(session => session.ToResponse()).ToList());
    }

    private static async Task<Ok<SessionResponse>> GetSession(Guid cubeId, Guid sessionId,
        SessionService sessionService, CancellationToken ct)
    {
        var session = await sessionService.GetAsync(cubeId, sessionId, ct);
        return TypedResults.Ok(session.ToResponse());
    }

    private static async Task<Ok<SessionResponse>> UpdateSession(Guid cubeId, Guid sessionId,
        SessionUpdateRequest request, SessionService sessionService, CancellationToken ct)
    {
        var session = await sessionService.UpdateAsync(cubeId, sessionId, request, ct);
        return TypedResults.Ok(session.ToResponse());
    }

    private static async Task<NoContent> DeleteSession(Guid cubeId, Guid sessionId, SessionService sessionService,
        CancellationToken ct)
    {
        await sessionService.DeleteAsync(cubeId, sessionId, ct);
        return TypedResults.NoContent();
    }
}