using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.Interfaces;

namespace SpeedCubeTimerAPI.Service;

public static class RepositoryExtensions
{
    public static async Task<Cube> OrThrowAsync(this ICubeRepository cubes, Guid id, CancellationToken ct) 
        => await cubes.FindByIdAsync(id, ct) ?? throw new CubeNotFoundException();
}