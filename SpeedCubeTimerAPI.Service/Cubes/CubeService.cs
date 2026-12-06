using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Service.Mappings;

namespace SpeedCubeTimerAPI.Service.Cubes;

public sealed class CubeService(ICubeRepository cubeRepository, ISessionRepository sessionRepository, IUnitOfWork unitOfWork, TimeProvider clock)
{
    /// <summary>
    /// Creates a new cube
    /// </summary>
    public async Task<Cube> CreateAsync(CubeCreateRequest request, CancellationToken ct)
    {
        var content = new CubeContent(request.Name, request.CubeType.ToCubeType(), request.CustomType,
            request.IsStickerless, request.IsMini, request.ColorScheme.ToColorScheme(),
            request.BaseColor.ToBaseColor());

        var cube = Cube.Create(content, clock.GetUtcNow());
        cubeRepository.Add(cube);

        await unitOfWork.SaveChangesAsync(ct);
        return cube;
    }

    /// <summary>
    /// Updates the cube
    /// </summary>
    public async Task<Cube> UpdateAsync(Guid id, CubeUpdateRequest request, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(id, ct);
        
        var typeBefore = cube.CubeType;
        cube.UpdateContent(request.Merge(cube.Content));

        if (cube.CubeType != typeBefore)
        {
            foreach (var session in await sessionRepository.ListByCubeAsync(cube.Id, ct))
                session.ClearEventIfIncompatible(cube.CubeType);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return cube;
    }
    
    public Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct) => cubeRepository.ListAsync(ct);
    public Task<Cube> GetAsync(Guid id, CancellationToken ct) => cubeRepository.GetByIdOrThrowAsync(id, ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        cubeRepository.Remove(await cubeRepository.GetByIdOrThrowAsync(id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }
}
