using Microsoft.AspNetCore.Http.HttpResults;
using SpeedCubeTimerAPI.Contracts;
using SpeedCubeTimerAPI.Contracts.User;
using SpeedCubeTimerAPI.Mappings;
using SpeedCubeTimerAPI.Service.Users;

namespace SpeedCubeTimerAPI.Endpoints;

public static class UserEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapUserEndpoints()
        {
            var me = app.MapGroup("/me");

            me.MapPost("", CreateUser)
                .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
                .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
            me.MapGet("", GetUser)
                .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
        }
    }

    private static async Task<Created<UserResponse>> CreateUser(UserCreateRequest request, UserService userService,
        CancellationToken ct)
    {
        var user = await userService.CreateAsync(request, ct);
        return TypedResults.Created($"{ApiRoutes.Prefix}/me", user.ToResponse());
    }

    private static async Task<Ok<UserResponse>> GetUser(UserService userService, CancellationToken ct)
    {
        var user = await userService.GetCurrentAsync(ct);
        return TypedResults.Ok(user.ToResponse());
    }
}