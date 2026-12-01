using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class WcaEventTests
{
    private static readonly DateTimeOffset T0 = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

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
}