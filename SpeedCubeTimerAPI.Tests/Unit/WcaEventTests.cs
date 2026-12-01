using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class WcaEventTests
{
    private static readonly DateTimeOffset T0 = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    private const string Fmc16 = "F' U R L' U B' D F2 U' R2 B L2 D2 F' U R";

    [Theory]
    [InlineData(null, CubeType.TwoByTwo, true)]
    [InlineData(null, CubeType.Other, true)]
    [InlineData(SessionEvent.OneHanded, CubeType.ThreeByThree, true)]
    [InlineData(SessionEvent.OneHanded, CubeType.TwoByTwo, false)]
    [InlineData(SessionEvent.Blindfolded, CubeType.ThreeByThree, true)]
    [InlineData(SessionEvent.Blindfolded, CubeType.FourByFour, true)]
    [InlineData(SessionEvent.Blindfolded, CubeType.FiveByFive, true)]
    [InlineData(SessionEvent.Blindfolded, CubeType.SixBySix, false)]
    [InlineData(SessionEvent.MultiBlind, CubeType.ThreeByThree, true)]
    [InlineData(SessionEvent.MultiBlind, CubeType.FourByFour, false)]
    [InlineData(SessionEvent.FewestMoves, CubeType.ThreeByThree, true)]
    [InlineData(SessionEvent.FewestMoves, CubeType.TwoByTwo, false)]
    [InlineData(SessionEvent.FewestMoves, CubeType.Other, false)]
    public void WCA_combinations(SessionEvent? sessionEvent, CubeType cubeType, bool allowed)
    {
        Assert.Equal(allowed, WcaEvents.IsAllowed(sessionEvent, cubeType));
        Assert.Equal(allowed ? sessionEvent : null, WcaEvents.Fit(sessionEvent, cubeType));
    }

    [Fact]
    public void New_session_with_an_event_that_does_not_fit_is_stored_as_Normal_without_errors()
    {
        var session = Session.Create(Guid.NewGuid(), null, SessionEvent.FewestMoves, CubeType.FourByFour, T0);
        Assert.Null(session.Event);
        
        var validSessionEvent = Session.Create(Guid.NewGuid(), "3BLD", SessionEvent.Blindfolded, CubeType.ThreeByThree, T0);
        Assert.Equal(SessionEvent.Blindfolded, validSessionEvent.Event);
    }

    [Fact]
    public void Renaming_session_without_changing_event_keeps_the_event()
    {
        var session = Session.Create(Guid.NewGuid(), "Fewest moves", SessionEvent.FewestMoves, CubeType.ThreeByThree, T0);
        session.UpdateData(new SessionData(true, "Few Moves", false, null), CubeType.ThreeByThree);
        Assert.Equal(("Few Moves", SessionEvent.FewestMoves), (session.Name, session.Event));
        
        // Using an event that doesn't fit the cube type, should result in the session event becoming null
        session.UpdateData(new SessionData(false, null, true, SessionEvent.OneHanded), CubeType.FourByFour);
        Assert.Equal(("Few Moves", null), (session.Name, session.Event));
    }

    [Theory]
    [InlineData(SessionEvent.Blindfolded, CubeType.FiveByFive, false)]
    [InlineData(SessionEvent.Blindfolded, CubeType.SixBySix, true)]
    [InlineData(SessionEvent.OneHanded, CubeType.TwoByTwo, true)]
    [InlineData(null, CubeType.Clock, false)]
    public void Changing_the_cube_type_clears_only_the_event_if_it_no_longer_fits(SessionEvent? sessionEvent,
        CubeType newType, bool cleared)
    {
        var session = Session.Create(Guid.NewGuid(), "Test session", sessionEvent, CubeType.ThreeByThree, T0);
        
        Assert.Equal(cleared, session.ClearEventIfIncompatible(newType));
        Assert.Equal(cleared ? null : sessionEvent, session.Event);
        Assert.Equal("Test session", session.Name);
    }
    
    #region notation

    [Theory]
    [InlineData(Fmc16, 16)]
    [InlineData("F' U R x Rw' U B' D F2 U' R2 B L2 D2 F' U R", 16)]
    [InlineData("F' U R L' y U R' D L2 U' F2 R B2 D2 L' U F", 16)]
    [InlineData(Fmc16 + " y", 16)]
    [InlineData("R2 U", 2)]
    [InlineData("Rw U", 2)]
    [InlineData("Rw2 Uw' Fw", 3)]
    [InlineData("x y2 z'", 0)]
    [InlineData("R U R'", 3)]
    [InlineData("2Rw U", 2)]                       // prefix 2 on a block counts as only one move
    [InlineData("2Rw' 2Uw2 2Fw 2Lw 2Bw' 2Dw2", 6)]
    [InlineData("Rw 2Rw' x", 2)]
    public void Valid_solution_and_move_count(string solution, int moves)
    {
        WcaResultRules.ValidateSolution(solution);
        Assert.Equal(moves, WcaResultRules.CountMoves(solution));
    }

    [Fact]
    public void Count_with_repeated_R_R_prime_counts_what_is_written()
    {
        var eighty = Fmc16 + string.Concat(Enumerable.Repeat(" R R'", 32));
        var eightyTwo = Fmc16 + string.Concat(Enumerable.Repeat(" R R'", 33));
        Assert.Equal(80, WcaResultRules.CountMoves(eighty));
        Assert.Equal(82, WcaResultRules.CountMoves(eightyTwo));
        
        WcaResultRules.ValidateSolution(eightyTwo);
    }

    [Theory]
    [InlineData("R2' U")] // not normalized
    [InlineData("r U")] // lowercase block
    [InlineData("R  U")] // two spaces
    [InlineData("M U")] // middle layer
    [InlineData("R U3")]
    [InlineData("")] // the app sends null
    [InlineData(" R U")]
    [InlineData("R U ")]
    [InlineData("R U\n")] // nor a trailing newline
    [InlineData("R\nU")]
    [InlineData("R\u0000U")]
    [InlineData("Rw' x2'")]
    [InlineData("E S")]
    [InlineData("1Rw")] // On 3x3x3 only prefix 2 (12a2, 1 < n < 3)
    [InlineData("3Rw")]
    [InlineData("2R U")] // the prefix only goes before a block
    [InlineData("2x")]
    [InlineData("2rw")]
    [InlineData("2 Rw")]
    public void Solution_not_in_strict_WCA_notation_is_INVALID_TIME_solution(string solution)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => WcaResultRules.ValidateSolution(solution));
        Assert.Equal(("INVALID_TIME", "solution", "solution"), (ex.ErrorCode, ex.Field, ex.Reason));
    }

    [Fact]
    public void Solution_over_1000_characters_or_200_moves_is_INVALID_TIME()
    {
        var tooManyMoves = string.Join(' ', Enumerable.Repeat("R2", 201));
        Assert.Equal("solution", Assert.Throws<InvalidTimeException>(() => WcaResultRules.ValidateSolution(tooManyMoves)).Reason);
        
        var tooLong = string.Join(' ', Enumerable.Repeat("x2", 334));
        Assert.True(tooLong.Length > 1000);
        Assert.Equal("solution", Assert.Throws<InvalidTimeException>(() => WcaResultRules.ValidateSolution(tooLong)).Reason);
        
        WcaResultRules.ValidateSolution(string.Join(' ', Enumerable.Repeat("R2", 200)));
        WcaResultRules.ValidateSolution(null);
    }
    #endregion
    
    #region multi_blind_and_penalties
    
    [Theory]
    [InlineData(2, 2)]
    [InlineData(1, 2)]
    [InlineData(2, 5)]
    [InlineData(0, 2)]
    [InlineData(100, 100)]
    [InlineData(null, null)]
    public void Valid_multi(int? solved, int? attempted) => WcaResultRules.ValidateMulti(solved, attempted);

    [Theory]
    [InlineData(1, 1, "multiAttempted")]
    [InlineData(1, 101, "multiAttempted")]
    [InlineData(5, 4, "multiSolved")]
    [InlineData(-1, 4, "multiSolved")]
    [InlineData(3, null, "multiAttempted")]
    [InlineData(null, 3, "multiSolved")]
    public void Invalid_multi_is_INVALID_TIME_multiBlind(int? solved, int? attempted, string field)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => WcaResultRules.ValidateMulti(solved, attempted));
        Assert.Equal((field, "multiBlind"), (ex.Field, ex.Reason));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(-2)]
    [InlineData(202)]
    public void Odd_or_out_of_range_penaltySeconds_is_INVALID_TIME(int seconds)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => WcaResultRules.ValidatePenaltySeconds(seconds));
        Assert.Equal(("penaltySeconds", "penaltySeconds"), (ex.Field, ex.Reason));
    }

    [Theory]
    [InlineData(3_000_000L, Penalty.None, 4, 3_004_000L)]
    [InlineData(3_000_000L, Penalty.PlusTwo, 4, 3_006_000L)]
    [InlineData(3_133_999L, Penalty.None, null, 3_133_999L)]
    [InlineData(3_000_000L, Penalty.Dnf, 4, null)]
    [InlineData(9_000L, Penalty.PlusTwo, null, 11_000L)]
    public void EffectiveMilliseconds_adds_penalty_and_penaltySeconds(long raw, Penalty penalty, int? seconds, long? effective)
    {
        var time = Time.Create(Guid.NewGuid(), Guid.NewGuid(),
            new NewTime(raw, penalty, Penalty.None, PenaltySeconds: seconds), T0);
        Assert.Equal(effective, time.EffectiveTimeMilliseconds);
    }

    [Fact]
    public void PenaltySeconds_without_measure_is_INVALID_TIME()
    {
        var ex = Assert.Throws<InvalidTimeException>(() => Time.Create(Guid.NewGuid(), Guid.NewGuid(),
            new NewTime(null, Penalty.Dnf, Penalty.None, PenaltySeconds: 4), T0));
        Assert.Equal(("penaltySeconds", "penaltySeconds"), (ex.Field, ex.Reason));
    }

    [Fact]
    public void Changing_penalty_without_penaltySeconds_key_keeps_it()
    {
        var time = Time.Create(Guid.NewGuid(), Guid.NewGuid(),
            new NewTime(3_000_000, Penalty.None, Penalty.None, PenaltySeconds: 4), T0);

        time.ChangePenalty(Penalty.PlusTwo);
        Assert.Equal((Penalty.PlusTwo, 4), (time.Penalty, time.PenaltySeconds));

        time.ChangePenalty(Penalty.None, new PenaltySecondsEdit(true, null));
        Assert.Equal((Penalty.None, (int?)null), (time.Penalty, time.PenaltySeconds));
    }

    [Fact]
    public void Result_is_kept_without_the_keys_and_cleared_with_null()
    {
        var time = Time.Create(Guid.NewGuid(), Guid.NewGuid(),
            new NewTime(3_000_000, Penalty.None, Penalty.None, Solution: Fmc16, MultiSolved: 3, MultiAttempted: 4), T0);

        time.ChangeResult(new ResultEdit(false, null, true, 4, 4));
        Assert.Equal((Fmc16, 4, 4), (time.Solution, time.MultiSolved, time.MultiAttempted));

        time.ChangeResult(new ResultEdit(true, null, false, null, null));
        Assert.Equal((null, 4, 4), (time.Solution, time.MultiSolved, time.MultiAttempted));
    }

    #endregion
}