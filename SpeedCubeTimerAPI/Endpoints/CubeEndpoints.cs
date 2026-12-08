using Microsoft.AspNetCore.Http.HttpResults;
using SpeedCubeTimerAPI.Contracts;
using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Mappings;
using SpeedCubeTimerAPI.Service.Cubes;

namespace SpeedCubeTimerAPI.Endpoints;

public static class CubeEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapCubeEndpoints()
        {
            var cubes = app.MapGroup("/cubes");
            
            cubes.MapPost("", CreateCube).Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
            cubes.MapGet("", ListCubes);
            cubes.MapGet("/{id:guid}", GetCube).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            cubes.MapPatch("/{id:guid}", UpdateCube).Produces<ErrorResponse>(StatusCodes.Status400BadRequest).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
            cubes.MapDelete("/{id:guid}", DeleteCube).Produces<ErrorResponse>(StatusCodes.Status404NotFound);
        }
    }

    private static async Task<Created<CubeResponse>> CreateCube(CubeCreateRequest request, CubeService cubeService,
        CancellationToken ct)
    {
        var cube = await cubeService.CreateAsync(request, ct);
        return TypedResults.Created($"{ApiRoutes.Prefix}/cubes/{cube.Id}", cube.ToResponse());
    }

    private static async Task<Ok<List<CubeResponse>>> ListCubes(CubeService cubeService, CancellationToken ct)
    {
        var cubes = await cubeService.ListAsync(ct);
        return TypedResults.Ok(cubes.Select(x => x.ToResponse()).ToList());
    }

    private static async Task<Ok<CubeResponse>> GetCube(Guid id, CubeService cubeService, CancellationToken ct)
    {
        var cube = await cubeService.GetAsync(id, ct);
        return TypedResults.Ok(cube.ToResponse());
    }

    private static async Task<Ok<CubeResponse>> UpdateCube(Guid id, CubeUpdateRequest request, CubeService cubeService,
        CancellationToken ct)
    {
        var cube = await cubeService.UpdateAsync(id, request, ct);
        return TypedResults.Ok(cube.ToResponse());
    }

    // Also deletes the associated sessions and times
    private static async Task<NoContent> DeleteCube(Guid id, CubeService cubeService, CancellationToken ct)
    {
        await cubeService.DeleteAsync(id, ct);
        return TypedResults.NoContent();
    }
}