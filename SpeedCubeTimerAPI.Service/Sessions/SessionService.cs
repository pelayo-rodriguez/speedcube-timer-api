using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Service.Mappings;

namespace SpeedCubeTimerAPI.Service.Sessions;

public sealed class SessionService(ICubeRepository cubeRepository, ISessionRepository sessionRepository, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<Session> CreateAsync(Guid cubeId, SessionCreateRequest request, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        var session = Session.Create(cube.Id, request.Name, request.Event.ToSessionEvent(), cube.CubeType,
            clock.GetUtcNow());

        sessionRepository.Add(session);
        await unitOfWork.SaveChangesAsync(ct);
        return session;
    }

    public async Task<IReadOnlyList<Session>> ListAsync(Guid cubeId, CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        return await sessionRepository.ListByCubeAsync(cube.Id, ct);
    }

    // The cube is checked first, a missing cube shows CUBE_NOT_FOUND instead of SESSION_NOT_FOUND
    public async Task<Session> GetAsync(Guid cubeId, Guid sessionId, CancellationToken ct)
    {
        await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        return await sessionRepository.GetOfCubeOrThrowAsync(sessionId, cubeId, ct);
    }

    public async Task<Session> UpdateAsync(Guid cubeId, Guid sessionId, SessionUpdateRequest request,
        CancellationToken ct)
    {
        var cube = await cubeRepository.GetByIdOrThrowAsync(cubeId, ct);
        var session = await sessionRepository.GetOfCubeOrThrowAsync(sessionId, cubeId, ct);

        session.UpdateData(request.ToSessionData(), cube.CubeType);
        await unitOfWork.SaveChangesAsync(ct);
        return session;
    }

    public async Task DeleteAsync(Guid cubeId, Guid sessionId, CancellationToken ct)
    {
        sessionRepository.Remove(await GetAsync(cubeId, sessionId, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }
}