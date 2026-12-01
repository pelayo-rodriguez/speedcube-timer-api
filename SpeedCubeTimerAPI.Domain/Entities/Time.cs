using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed class Time : Entity<Guid>
{
    public const long MaxRawMilliseconds = 999999999;
    public const int MaxCommentLength = 500;
    
    public Guid CubeId { get; private set; }
    public Guid SessionId { get; private set; }
    public long? RawMilliseconds { get; private set; } // Only null if the time was DNF
    public Penalty Penalty { get; private set; }
    public Penalty InspectionPenalty { get; private set; }
    public int? PenaltySeconds { get; private set; } // Extra seconds in multi blind, must be an even number (+2 for each penalty)
    public Scramble? Scramble { get; private set; }
    public string? Comment { get; private set; }
    public string? Solution { get; private set; } // Only used in fewest moves
    public int? MultiSolved { get; private set; } // Only used in multi blind
    public int? MultiAttempted { get; private set; } // Only used in multi blind
    public bool PenaltyLocked => InspectionPenalty == Penalty.Dnf; // If the DNF was during inspection the user can't change it

    // Penalty seconds from multi blind add on top of the penalty, so a +2 still counts here
    public long? EffectiveTimeMilliseconds => Penalty switch
    {
        Penalty.Dnf => null,
        Penalty.PlusTwo => RawMilliseconds + 2000 + 1000L * (PenaltySeconds ?? 0),
        _ => RawMilliseconds + 1000L * (PenaltySeconds ?? 0)
    };
    
    // Empty constructor for EF
    private Time() : base(Guid.Empty, default)
    {
        
    }

    private Time(Guid id, Guid cubeId, Guid sessionId, NewTime data, Penalty penalty, Scramble? scramble,
        DateTimeOffset createdAt) : base(id, createdAt)
    {
        CubeId = cubeId;
        SessionId = sessionId;
        RawMilliseconds = data.RawMilliseconds;
        Penalty = penalty;
        InspectionPenalty = data.InspectionPenalty;
        PenaltySeconds = data.PenaltySeconds;
        Scramble = scramble;
        Comment = data.Comment;
        Solution = data.Solution;
        MultiSolved = data.MultiSolved;
        MultiAttempted = data.MultiAttempted;
    }

    public static Time Create(Guid cubeId, Guid sessionId, NewTime data, DateTimeOffset createdAt)
    {
        // A DNF during inspection always wins, a +2 is added on the client but the user might have removed it
        var effective = data.InspectionPenalty == Penalty.Dnf ? Penalty.Dnf : data.Penalty;
        ValidateMeasure(data.RawMilliseconds, effective, ErrorFields.RawMilliseconds);
        
        var scramble = Scramble.From(data.ScrambleMovements);
        ValidateComment(data.Comment);
        WcaResultRules.ValidateSolution(data.Solution);
        WcaResultRules.ValidateMulti(data.MultiSolved, data.MultiAttempted);
        WcaResultRules.ValidatePenaltySeconds(data.PenaltySeconds);
        WcaResultRules.RequireMeasureForPenaltySeconds(data.PenaltySeconds, data.RawMilliseconds);
        
        return new Time(Guid.CreateVersion7(createdAt), cubeId, sessionId, data, effective, scramble, createdAt);
    }

    public void ChangePenalty(Penalty? newPenalty, PenaltySecondsEdit penaltySeconds = default)
    {
        var penalty = newPenalty ?? Penalty;
        var seconds = penaltySeconds.Has ? penaltySeconds.Value : PenaltySeconds;
        
        WcaResultRules.ValidatePenaltySeconds(seconds);

        if (PenaltyLocked)
        {
            if (penalty != Penalty.Dnf)
                throw new PenaltyLockedException();

            return;
        }
        
        ValidateMeasure(RawMilliseconds, penalty, ErrorFields.Penalty);
        WcaResultRules.RequireMeasureForPenaltySeconds(seconds, RawMilliseconds);

        Penalty = penalty;
        PenaltySeconds = seconds;
    }

    public void ChangeResult(ResultEdit edit)
    {
        edit.Validate();
        
        if (edit.HasSolution)
            Solution = edit.Solution;

        if (edit.HasMulti)
        {
            MultiSolved = edit.MultiSolved;
            MultiAttempted = edit.MultiAttempted;
        }
    }
    
    public void ChangeSession(Guid sessionId) => SessionId = sessionId;

    public void ChangeComment(string? comment)
    {
        ValidateComment(comment);
        Comment = comment;
    }
    
    public static void ValidateComment(string? comment) 
        => TextRules.Require(comment, ErrorFields.Comment, 1, MaxCommentLength, Invalid);

    private static InvalidTimeException Invalid(string message, string field) => new(message, field);

    private static void ValidateMeasure(long? rawMilliseconds, Penalty penalty, string field)
    {
        if (rawMilliseconds == null)
        {
            if (penalty !=  Penalty.Dnf)
                throw new InvalidTimeException("RawMilliseconds cannot be null if the penalty is not a DNF", field);
            return;
        }

        if (rawMilliseconds < 0 || rawMilliseconds > MaxRawMilliseconds)
            throw new InvalidTimeException("RawMilliseconds is off limits", ErrorFields.RawMilliseconds);
    }
}