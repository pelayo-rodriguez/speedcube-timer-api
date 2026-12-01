using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed record ResultEdit(
    bool HasSolution,
    string? Solution,
    bool HasMulti,
    int? MultiSolved,
    int? MultiAttempted)
{
    public void Validate()
    {
        if (HasSolution)
            WcaResultRules.ValidateSolution(Solution);
        
        if (HasMulti)
            WcaResultRules.ValidateMulti(MultiSolved, MultiAttempted);
    }
}