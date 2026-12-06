using SpeedCubeTimerAPI.Contracts.Time;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Service.Mappings;

namespace SpeedCubeTimerAPI.Service.Times;

public sealed class TimeService(ISessionRepository sessionRepository, ITimeRepository timeRepository, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<Time> CreateAsync(Guid sessionId, TimeCreateRequest request, CancellationToken ct)
    {
        var session = await sessionRepository.GetByIdOrThrowAsync(sessionId, ct);
        var data = new NewTime(
            request.RawMilliseconds,
            request.Penalty.ToPenalty(),
            request.InspectionPenalty.ToPenalty(ErrorFields.InspectionPenalty),
            request.ScrambleMovements,
            request.Comment,
            request.PenaltySeconds,
            request.Solution,
            request.MultiSolved,
            request.MultiAttempted);

        var time = Time.Create(session.CubeId, sessionId, data, clock.GetUtcNow());
        
        timeRepository.Add(time);
        await unitOfWork.SaveChangesAsync(ct);

        return time;
    }

    public Task<Time> GetAsync(Guid timeId, CancellationToken ct) 
        => timeRepository.GetByIdOrThrowAsync(timeId, ct);

    public async Task<IReadOnlyList<Time>> ListAsync(Guid sessionId, CancellationToken ct)
    {
        var session = await sessionRepository.GetByIdOrThrowAsync(sessionId, ct);
        return await timeRepository.ListBySessionAsync(session.Id, ct);
    }

    public async Task<Time> ChangePenaltyAsync(Guid timeId, PenaltyUpdateRequest request, CancellationToken ct)
    {
        var time = await timeRepository.GetByIdOrThrowAsync(timeId, ct);
        
        // penaltySeconds keeps its value when the field is not sent
        time.ChangePenalty(request.Penalty.ToPenalty(), request.ToPenaltySecondsEdit());
        await unitOfWork.SaveChangesAsync(ct);
        return time;
    }

    // Only to another session of the same cube, if the session is a session from another cube gives SESSION_NOT_FOUND
    public async Task<Time> ChangeSessionAsync(Guid timeId, TimeSessionUpdateRequest request, CancellationToken ct)
    {
        var time = await timeRepository.GetByIdOrThrowAsync(timeId, ct);

        if (request.SessionId is null)
            throw new InvalidTimeException("A time cannot be left without a session", ErrorFields.SessionId);

        var session = await sessionRepository.GetOfCubeOrThrowAsync(request.SessionId.Value, time.CubeId, ct);
        
        time.ChangeSession(session.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return time;
    }

    public async Task<Time> ChangeCommentAsync(Guid timeId, CommentUpdateRequest request, CancellationToken ct)
    {
        var time = await timeRepository.GetByIdOrThrowAsync(timeId, ct);
        
        time.ChangeComment(request.Comment);
        await unitOfWork.SaveChangesAsync(ct);
        return time;
    }

    public async Task<Time> ChangeResultAsync(Guid timeId, ResultUpdateRequest request, CancellationToken ct)
    {
        var time = await timeRepository.GetByIdOrThrowAsync(timeId, ct);
        
        time.ChangeResult(request.ToResultEdit());
        await unitOfWork.SaveChangesAsync(ct);
        return time;
    }

    public async Task DeleteAsync(Guid timeId, CancellationToken ct)
    {
        timeRepository.Remove(await timeRepository.GetByIdOrThrowAsync(timeId, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }
}