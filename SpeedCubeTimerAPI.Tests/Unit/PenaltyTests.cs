using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class PenaltyTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    private static Time NewTime(long? raw = 12345, Penalty penalty = Penalty.None, Penalty inspection = Penalty.None)
        => Time.Create(Guid.NewGuid(), Guid.NewGuid(), new NewTime(raw, penalty, inspection), T0);

    [Theory]
    [InlineData(Penalty.None, Penalty.Dnf, Penalty.Dnf)]
    [InlineData(Penalty.PlusTwo, Penalty.Dnf, Penalty.Dnf)]
    [InlineData(Penalty.None, Penalty.PlusTwo, Penalty.None)]
    [InlineData(Penalty.PlusTwo, Penalty.PlusTwo, Penalty.PlusTwo)]
    [InlineData(Penalty.Dnf, Penalty.PlusTwo, Penalty.Dnf)]
    [InlineData(Penalty.PlusTwo, Penalty.None, Penalty.PlusTwo)]
    public void Creating_a_time_only_enforces_the_inspection_DNF(Penalty penalty, Penalty inspection, Penalty expected)
    {
        var time = NewTime(9000, penalty, inspection);

        Assert.Equal(expected, time.Penalty);
        Assert.Equal(inspection, time.InspectionPenalty);
        Assert.Equal(inspection == Penalty.Dnf, time.PenaltyLocked);
        Assert.Equal(T0, time.CreatedAt);
    }

    [Fact]
    public void Inspection_plusTwo_can_be_removed()
    {
        var time = NewTime(penalty: Penalty.PlusTwo, inspection: Penalty.PlusTwo);
        Assert.Equal(14345, time.EffectiveTimeMilliseconds);
        
        time.ChangePenalty(Penalty.None);
        
        Assert.Equal(Penalty.None, time.Penalty);
        Assert.Equal(12345, time.EffectiveTimeMilliseconds);
    }

    [Theory]
    [InlineData(Penalty.None)]
    [InlineData(Penalty.PlusTwo)]
    public void Inspection_DNF_locks_the_penalty(Penalty penalty)
    {
        var time = NewTime(inspection: Penalty.Dnf);
        
        Assert.Throws<PenaltyLockedException>(() => time.ChangePenalty(penalty));
        Assert.Equal(Penalty.Dnf, time.Penalty);
        Assert.Null(time.EffectiveTimeMilliseconds);
    }

    [Fact]
    public void Keeping_a_locked_time_as_DNF_is_not_an_error_and_changes_nothing()
    {
        var time = NewTime(inspection: Penalty.Dnf);
        
        time.ChangePenalty(Penalty.Dnf, new PenaltySecondsEdit(true, 2));
        
        Assert.Equal((Penalty.Dnf, null), (time.Penalty, time.PenaltySeconds));
    }

    [Fact]
    public void PenaltyLocked_is_409_PENALTY_LOCKED()
    {
        var ex = Assert.Throws<PenaltyLockedException>(() => NewTime(inspection: Penalty.Dnf).ChangePenalty(Penalty.None));
        Assert.Equal(("PENALTY_LOCKED", 409), (ex.ErrorCode, ex.StatusCode));
    }

    [Theory]
    [InlineData(Penalty.None)]
    [InlineData(Penalty.PlusTwo)]
    public void Without_measure_only_DNF_is_allowed(Penalty penalty)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => NewTime(null, penalty));
        Assert.Equal("rawMilliseconds", ex.Field);

        var dnf = NewTime(null, Penalty.Dnf);
        Assert.Equal("penalty", Assert.Throws<InvalidTimeException>(() => dnf.ChangePenalty(penalty)).Field);
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(1000000000L)]
    public void Measure_out_of_range_is_INVALID_TIME(long raw)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => NewTime(raw));
        Assert.Equal(("INVALID_TIME", "rawMilliseconds"), (ex.ErrorCode, ex.Field));
    }
    
    [Theory]
    [InlineData(0L)]
    [InlineData(Time.MaxRawMilliseconds)]
    public void Measure_at_the_limits_is_valid(long raw) => Assert.Equal(raw, NewTime(raw).RawMilliseconds);
}