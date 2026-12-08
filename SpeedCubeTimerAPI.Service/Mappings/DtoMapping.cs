using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Contracts.Time;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Service.Mappings;

internal static class DtoMapping
{
    extension(CubeTypeDto? dto)
    {
        public CubeType ToCubeType() => dto switch
        {
            CubeTypeDto.TwoByTwo => CubeType.TwoByTwo,
            CubeTypeDto.ThreeByThree => CubeType.ThreeByThree,
            CubeTypeDto.FourByFour => CubeType.FourByFour,
            CubeTypeDto.FiveByFive => CubeType.FiveByFive,
            CubeTypeDto.SixBySix => CubeType.SixBySix,
            CubeTypeDto.SevenBySeven => CubeType.SevenBySeven,
            CubeTypeDto.Pyraminx => CubeType.Pyraminx,
            CubeTypeDto.Megaminx => CubeType.Megaminx,
            CubeTypeDto.Clock => CubeType.Clock,
            CubeTypeDto.SquareOne => CubeType.SquareOne,
            CubeTypeDto.Other => CubeType.Other,
            CubeTypeDto.Skewb => CubeType.Skewb,
            null => throw new InvalidCubeException("Cube type is required", ErrorFields.CubeType),
            _ => throw new InvalidCubeException("Invalid cube type", ErrorFields.CubeType)
        };
    }

    extension(PenaltyDto? dto)
    {
        public Penalty ToPenalty(string field = ErrorFields.Penalty) => dto switch
        {
            PenaltyDto.None => Penalty.None,
            PenaltyDto.Dnf => Penalty.Dnf,
            PenaltyDto.PlusTwo => Penalty.PlusTwo,
            null => throw new InvalidTimeException($"{field} is required", field),
            _ => throw new InvalidTimeException($"Invalid {field}", field)
        };
    }

    extension(SessionEventDto? dto)
    {
        public SessionEvent? ToSessionEvent() => dto switch
        {
            null => null,
            SessionEventDto.OneHanded => SessionEvent.OneHanded,
            SessionEventDto.Blindfolded => SessionEvent.Blindfolded,
            SessionEventDto.MultiBlind => SessionEvent.MultiBlind,
            SessionEventDto.FewestMoves => SessionEvent.FewestMoves,
            _ => throw new InvalidSessionException("Unknown session event", ErrorFields.Event)
        };
    }

    extension(IReadOnlyList<string>? faces)
    {
        public CubeColorScheme? ToColorScheme() => faces is null ? null : CubeColorScheme.Create(faces);
    }

    extension(string? color)
    {
        public CubeBaseColor? ToBaseColor() => color is null ? null : CubeBaseColor.Create(color);
    }

    extension(CubeUpdateRequest data)
    {
        public CubeContent Merge(CubeContent current) => new(
            data.Name.Or(current.Name),
            data.CubeType.IsPresent ? data.CubeType.Value.ToCubeType() : current.CubeType,
            data.CustomType.Or(current.CustomType),
            data.IsStickerless.Or(current.IsStickerless),
            data.IsMini.Or(current.IsMini),
            data.ColorScheme.IsPresent ? data.ColorScheme.Value.ToColorScheme() : current.ColorScheme,
            data.BaseColor.IsPresent ? data.BaseColor.Value.ToBaseColor() : current.BaseColor);
    }

    extension(SessionUpdateRequest request)
    {
        public SessionData ToSessionData()
            => new(request.Name.IsPresent, request.Name.Or(null), request.Event.IsPresent,
                request.Event.Or(null).ToSessionEvent());
    }

    extension(ResultUpdateRequest request)
    {
        // multiSolved and multiAttempted go together, if only one is sent, 400 INVALID_TIME
        public ResultEdit ToResultEdit()
        {
            if (request.MultiSolved.IsPresent != request.MultiAttempted.IsPresent)
                throw new InvalidTimeException("multiSolved and multiAttempted must go together",
                    request.MultiSolved.IsPresent ? ErrorFields.MultiAttempted : ErrorFields.MultiSolved,
                    ErrorReasons.MultiBlind);

            return new ResultEdit(request.Solution.IsPresent, request.Solution.Or(null),
                request.MultiSolved.IsPresent, request.MultiSolved.Or(null), request.MultiAttempted.Or(null));
        }
    }

    extension(PenaltyUpdateRequest request)
    {
        public PenaltySecondsEdit ToPenaltySecondsEdit()
            => new(request.PenaltySeconds.IsPresent, request.PenaltySeconds.Or(null));
    }
}