using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Service.Mappings;

namespace SpeedCubeTimerAPI.Service.Sessions;

public sealed class SessionService(ICubeRepository cubeRepository, ISessionRepository sessionRepository, TimeProvider clock)
{
    public async Task<Session> CreateAsync(Guid cubeId, SessionCreateRequest request, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        var session = Session.Create(cube.Id, request.Name, request.Event.ToSessionEvent(), cube.CubeType,
            clock.GetUtcNow());
        
        return await sessionRepository.SaveAsync(session, ct);
    }

    public async Task<IReadOnlyList<Session>> ListAsync(Guid cubeId, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        return await sessionRepository.ListByCubeAsync(cube.Id, ct);
    }

    public async Task<Session> UpdateAsync(Guid cubeId, Guid sessionId, SessionUpdateRequest request,
        CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        var session = await sessionRepository.GetOfCubeOrThrowAsync(sessionId, cubeId, ct);

        if (!request.Name.IsPresent && !request.Event.IsPresent)
            return session;
       
        session.UpdateData(request.ToSessionData(), cube.CubeType);
        return await sessionRepository.SaveAsync(session, ct);
    }

    public async Task DeleteAsync(Guid cubeId, Guid sessionId, CancellationToken ct)
    {
        await cubeRepository.GetByIdOrThrowAsync(cubeId, ct); // A missing cube gives CUBE_NOT_FOUND, not SESSION_NOT_FOUND 
        await sessionRepository.DeleteAsync(await sessionRepository.GetOfCubeOrThrowAsync(sessionId, cubeId, ct), ct);
    }
}