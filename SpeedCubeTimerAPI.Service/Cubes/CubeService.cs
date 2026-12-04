using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Service.Mappings;

namespace SpeedCubeTimerAPI.Service.Cubes;

public sealed class CubeService(ICubeRepository cubeRepository, ISessionRepository sessionRepository, TimeProvider clock)
{
    /// <summary>
    /// Creates a new cube
    /// </summary>
    public async Task<Cube> CreateAsync(CubeCreateRequest request, CancellationToken ct)
    {
        var content = new CubeContent(request.Name, request.CubeType.ToCubeType(), request.CustomType,
            request.IsStickerless, request.IsMini, request.ColorScheme.ToColorScheme(),
            request.BaseColor.ToBaseColor());
        
        return await cubeRepository.SaveAsync(Cube.Create(content, clock.GetUtcNow()), ct);
    }

    /// <summary>
    /// Updates the cube
    /// </summary>
    public async Task<Cube> UpdateAsync(Guid id, CubeUpdateRequest request, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(id, ct);
        
        var typeBefore = cube.CubeType;
        cube.UpdateContent(request.Merge(cube.Content));
        
        await cubeRepository.SaveAsync(cube, ct);

        if (cube.CubeType == typeBefore)
            return cube;
        
        // Clean the events if the new Type is not compatible with the event type
        foreach (var session in await sessionRepository.ListByCubeAsync(cube.Id, ct))
        {
            if (session.ClearEventIfIncompatible(cube.CubeType))
                await sessionRepository.SaveAsync(session, ct);
        }

        return cube;
    }
    
    public Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct) => cubeRepository.ListAsync(ct);
    public Task<Cube> GetAsync(Guid id, CancellationToken ct) => cubeRepository.GetByIdOrThrowAsync(id, ct);
    public async Task DeleteAsync(Guid id, CancellationToken ct) => await cubeRepository.DeleteAsync(await cubeRepository.GetByIdOrThrowAsync(id, ct), ct);
}