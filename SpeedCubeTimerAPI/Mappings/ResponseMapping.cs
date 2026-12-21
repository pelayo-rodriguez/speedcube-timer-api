using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Contracts.Time;
using SpeedCubeTimerAPI.Contracts.User;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;

namespace SpeedCubeTimerAPI.Mappings;

public static class ResponseMapping
{
    extension(CubeType cubeType)
    {
        public CubeTypeDto ToDto() => cubeType switch
        {
            CubeType.TwoByTwo => CubeTypeDto.TwoByTwo,
            CubeType.ThreeByThree => CubeTypeDto.ThreeByThree,
            CubeType.FourByFour => CubeTypeDto.FourByFour,
            CubeType.FiveByFive => CubeTypeDto.FiveByFive,
            CubeType.SixBySix => CubeTypeDto.SixBySix,
            CubeType.SevenBySeven => CubeTypeDto.SevenBySeven,
            CubeType.Pyraminx => CubeTypeDto.Pyraminx,
            CubeType.Megaminx => CubeTypeDto.Megaminx,
            CubeType.Clock => CubeTypeDto.Clock,
            CubeType.SquareOne => CubeTypeDto.SquareOne,
            CubeType.Skewb => CubeTypeDto.Skewb,
            CubeType.Other => CubeTypeDto.Other,
            _ => throw new ArgumentOutOfRangeException(nameof(cubeType))
        };
    }

    extension(Penalty penalty)
    {
        public PenaltyDto ToDto() => penalty switch
        {
            Penalty.None => PenaltyDto.None,
            Penalty.Dnf => PenaltyDto.Dnf,
            Penalty.PlusTwo => PenaltyDto.PlusTwo,
            _ => throw new ArgumentOutOfRangeException(nameof(penalty))
        };
    }
    
    extension(SessionEvent? sessionEvent)
    {
        public SessionEventDto? ToDto() => sessionEvent switch
        {
            null => null,
            SessionEvent.OneHanded => SessionEventDto.OneHanded,
            SessionEvent.Blindfolded => SessionEventDto.Blindfolded,
            SessionEvent.FewestMoves => SessionEventDto.FewestMoves,
            SessionEvent.MultiBlind => SessionEventDto.MultiBlind,
            _ => throw new ArgumentOutOfRangeException(nameof(sessionEvent))
        };
    }

    extension(Cube cube)
    {
        public CubeResponse ToResponse() => new(
            cube.Id,
            cube.Name,
            cube.CubeType.ToDto(),
            cube.CustomType,
            cube.IsStickerless,
            cube.IsMini,
            cube.ColorScheme?.Faces,
            cube.BaseColor?.Color,
            cube.CreatedAt);
    }

    extension(Session session)
    {
        public SessionResponse ToResponse() => new(
            session.Id,
            session.CubeId,
            session.Name,
            session.Event.ToDto(),
            session.CreatedAt);
    }

    extension(Time time)
    {
        public TimeResponse ToResponse() => new(
            time.Id,
            time.CubeId,
            time.SessionId,
            time.RawMilliseconds,
            time.Penalty.ToDto(),
            time.InspectionPenalty.ToDto(),
            time.PenaltyLocked,
            time.PenaltySeconds,
            time.EffectiveMilliseconds,
            time.Scramble?.Movements,
            time.Comment,
            time.Solution,
            time.MultiSolved,
            time.MultiAttempted,
            time.CreatedAt);
    }

    extension(User user)
    {
        public UserResponse ToResponse() => new(
            user.Id,
            user.Name,
            user.CreatedAt);
    }
}