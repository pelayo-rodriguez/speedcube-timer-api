using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.Interfaces;

namespace SpeedCubeTimerAPI.Service;

public static class RepositoryExtensions
{
    extension(ICubeRepository cubes)
    {
        public async Task<Cube> GetByIdOrThrowAsync(Guid id, CancellationToken ct) 
            => await cubes.FindByIdAsync(id, ct) ?? throw new CubeNotFoundException();
    }

    extension(ISessionRepository sessions)
    {
        public async Task<Session> GetByIdOrThrowAsync(Guid id, CancellationToken ct)
            => await sessions.FindByIdAsync(id, ct) ?? throw new SessionNotFoundException();
    
        public async Task<Session> GetOfCubeOrThrowAsync(Guid id, Guid cubeId, CancellationToken ct)
            => await sessions.FindByIdAsync(id, ct) is { } session && session.CubeId == cubeId ? session : throw new SessionNotFoundException();
    }

    extension(ITimeRepository times)
    {
        public async Task<Time> GetByIdOrThrowAsync(Guid id, CancellationToken ct)
            => await times.FindByIdAsync(id, ct) ?? throw new TimeNotFoundException();   
    }
}