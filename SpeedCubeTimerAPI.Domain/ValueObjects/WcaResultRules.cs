using System.Text.RegularExpressions;
using SpeedCubeTimerAPI.Domain.Exceptions;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

public static partial class WcaResultRules
{
    public const int MaxSolutionLength = 1000;
    public const int MaxSolutionMoves = 200;
    public const int MinMultiAttempted = 2;
    public const int MaxMultiAttempted = 100;
    public const int MaxPenaltySeconds = 200;

    // WCA notation, face, outer block (2Rw is Rw), rotation, without suffix, ' or 2, separated by a space
    [GeneratedRegex(@"\A(?:2?[UDFBLR]w|[UDFBLR]|[xyz])['2]?(?: (?:2?[UDFBLR]w|[UDFBLR]|[xyz])['2]?)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex SolutionPattern();

    public static void ValidateSolution(string? solution)
    {
        if (solution is null)
            return;
        
        if (solution.Length is 0 or > MaxSolutionLength)
            throw new InvalidTimeException($"Solution must be between 1 and {MaxSolutionLength} characters", ErrorFields.Solution, ErrorReasons.Solution);
        
        if (!SolutionPattern().IsMatch(solution))
            throw new InvalidTimeException("Solution is not WCA notation", ErrorFields.Solution, ErrorReasons.Solution);
        
        if (CountMoves(solution) > MaxSolutionMoves)
            throw new InvalidTimeException($"Solution has more than {MaxSolutionMoves} moves", ErrorFields.Solution, ErrorReasons.Solution);
    }

    // Rotations do not count
    public static int CountMoves(string solution)
        => solution.Split(' ').Count(x => x[0] is not ('x' or 'y' or 'z'));

    public static void ValidateMulti(int? solved, int? attempted)
    {
        if (solved is null && attempted is null)
            return;
        
        if (solved is null || attempted is null)
            throw new InvalidTimeException("multiSolved and multiAttempted must go together", solved is null ? ErrorFields.MultiSolved : ErrorFields.MultiAttempted, ErrorReasons.MultiBlind);

        if (attempted < MinMultiAttempted || attempted > MaxMultiAttempted)
            throw new InvalidTimeException(
                $"multiAttempted must be between {MinMultiAttempted} and {MaxMultiAttempted}",
                ErrorFields.MultiAttempted, ErrorReasons.MultiBlind);

        if (solved < 0 || solved > attempted)
            throw new InvalidTimeException("multiSolved must be between 0 and multiAttempted", ErrorFields.MultiSolved,
                ErrorReasons.MultiBlind);
    }

    public static void ValidatePenaltySeconds(int? penaltySeconds)
    {
        if (penaltySeconds is { } seconds && (seconds < 0 || seconds > MaxPenaltySeconds || seconds % 2 != 0))
            throw new InvalidTimeException($"penaltySeconds must be an even number between 0 and {MaxPenaltySeconds}",
                ErrorFields.PenaltySeconds, ErrorReasons.PenaltySeconds);
    }

    public static void RequireMeasureForPenaltySeconds(int? penaltySeconds, long? rawMilliseconds)
    {
        if (penaltySeconds is not null && rawMilliseconds is null)
            throw new InvalidTimeException("penaltySeconds needs rawMilliseconds", ErrorFields.PenaltySeconds,
                ErrorReasons.PenaltySeconds);
    }
}