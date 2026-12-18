using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;
using Xunit.Sdk;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class ValidationTests
{
    private static InvalidCubeException Invalid(string message, string field) => new(message, field);
    private static readonly DateTimeOffset T0 = new(2026, 11, 30, 10, 0, 0, TimeSpan.Zero);

    private static Time NewTime(string? comment = null, string? scramble = null)
        => Time.Create(Guid.NewGuid(), Guid.NewGuid(),
            new NewTime(9000, Penalty.None, Penalty.None, ScrambleMovements: scramble, Comment: comment), T0);
    
    private static CubeContent Content(
        string? name = "Moyu Weilong", 
        CubeType cubeType = CubeType.ThreeByThree,
        string? customType = null) => new(name, cubeType, customType, false, false, null, null);
    
    // TextRules
    #region TextRules

    [Fact]
    public void Null_is_valid_unless_required()
    {
        Assert.Null(TextRules.Require(null, "name", 1, 5, Invalid));
        Assert.Equal("name", Assert.Throws<InvalidCubeException>(() 
            => TextRules.Require(null, "name", 1, 5, Invalid, allowNull: false)).Field);
    }
    
    [Theory]
    [InlineData("a")]
    [InlineData("qwert")]
    public void Text_within_length_is_valid(string text) 
        => Assert.Equal(text, TextRules.Require(text, "name", 1, 5, Invalid));
    
    [Theory]
    [InlineData("")]
    [InlineData("qwerty")]
    [InlineData("qw\0e")]
    public void Text_out_of_length_or_with_nul_is_invalid(string text) 
        => Assert.Throws<InvalidCubeException>(() => TextRules.Require(text, "name", 1, 5, Invalid));

    [Fact]
    public void Blank_text_only_when_allowed()
    {
        Assert.Equal("  ", TextRules.Require("  ", "name", 1, 5, Invalid));
        Assert.Throws<InvalidCubeException>(() => TextRules.Require("  ", "name", 1, 5, Invalid, allowBlank: false));
    }

    [Fact]
    public void TextRules_counts_UTF16_units()
    {
        // Important, some users have emojis on their cube names
        var twoUnits = "🤯"; 
        Assert.Equal(twoUnits, TextRules.Require(twoUnits, "name", 1, 2, Invalid));
        Assert.Throws<InvalidCubeException>(() => TextRules.Require(twoUnits, "name", 1, 1, Invalid));
    }
    
    #endregion
    
    #region Colors

    [Theory]
    [InlineData("FFFFFF")]
    [InlineData("#FFF")]
    [InlineData("#GGGGGG")]
    [InlineData("#AABBCC\n")]
    public void Base_color_that_is_not_RRGGBB_is_INVALID_COLOR(string? color)
    {
        var ex = Assert.Throws<InvalidColorException>(() => CubeBaseColor.Create(color));
        Assert.Equal(("INVALID_COLOR", "baseColor"), (ex.ErrorCode, ex.Field));
    }

    [Fact]
    public void Color_scheme_of_1_to_12_colors_and_value_equality()
    {
        string[] faces = ["#FFFFFF", "#FFD500", "#009B48", "#0046AD", "#B71234", "#FF5800"];
        Assert.Equal(CubeColorScheme.Create(faces), CubeColorScheme.Create([.. faces]));
        Assert.NotEqual(CubeColorScheme.Create(faces), CubeColorScheme.Create([.. faces.Reverse()]));
        
        Assert.Equal("colorScheme", Assert.Throws<InvalidColorException>(() => CubeColorScheme.Create([])).Field);
        Assert.Throws<InvalidColorException>(() => CubeColorScheme.Create(Enumerable.Repeat("#FFFFFF", 13).ToList()));
        Assert.Throws<InvalidColorException>(() => CubeColorScheme.Create(["#FFFFFF", "red"]));
    }
    
    [Theory]
    [InlineData("#FFFFFF")]
    [InlineData("#ffd500")]
    public void Valid_base_color(string color) => Assert.Equal(color, CubeBaseColor.Create(color).Color);
    #endregion
    
    #region Cube

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("R\u0000U")]
    public void Missing_empty_or_nul_cube_name_is_INVALID_CUBE(string? name)
    {
        var ex = Assert.Throws<InvalidCubeException>(() => Cube.Create(Content(name), T0));
        Assert.Equal(("INVALID_CUBE", "name"), (ex.ErrorCode, ex.Field));
    }

    [Fact]
    public void Cube_name_of_100_is_valid_and_101_is_not()
    {
        Assert.Equal(100, Cube.Create(Content(new string('a', 100)), T0).Name.Length);
        Assert.Throws<InvalidCubeException>(() => Cube.Create(Content(new string('a', 101)), T0));
    }

    [Fact]
    public void Invalid_cube_edit_changes_nothing()
    {
        var cube = Cube.Create(Content(), T0);

        Assert.Throws<InvalidCubeException>(() => cube.UpdateContent(Content("")));
        Assert.Equal("Moyu Weilong", cube.Name);
    }

    [Fact]
    public void CustomType_only_with_type_other()
    {
        Assert.Equal("Mirror", Cube.Create(Content(cubeType: CubeType.Other, customType: "Mirror"), T0).CustomType);

        var ex = Assert.Throws<InvalidCubeException>(() => Cube.Create(Content(customType: "Mirror"), T0));
        Assert.Equal("customType", ex.Field);
        
        Assert.Throws<InvalidCubeException>(() => Cube.Create(Content(cubeType: CubeType.Other, customType: " "), T0));
        Assert.Throws<InvalidCubeException>(() => Cube.Create(Content(cubeType: CubeType.Other, customType: new string('a', 51)), T0));
    }
    #endregion
    
    #region Session

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("3x3 session")]
    public void Null_or_blank_session_name_is_valid(string? name)
        => Assert.Equal(name, Session.Create(Guid.NewGuid(), name, null, CubeType.ThreeByThree, T0).Name);

    [Theory]
    [InlineData("")]
    [InlineData("a\u0000")]
    public void Empty_or_nul_session_name_is_INVALID_SESSION(string name)
    {
        var ex = Assert.Throws<InvalidSessionException>(() => Session.Create(Guid.NewGuid(), name, null, CubeType.ThreeByThree,T0));
        Assert.Equal(("INVALID_SESSION", "name"), (ex.ErrorCode, ex.Field));
    }
    
    [Fact]
    public void Session_name_over_100_is_INVALID_SESSION()
    {
        var session = Session.Create(Guid.NewGuid(), new string('a', 100), null, CubeType.ThreeByThree, T0);
        
        Assert.Throws<InvalidSessionException>(() => session.UpdateData(new SessionData(true, new string('a', 101), false, null), CubeType.ThreeByThree));
        
        Assert.Equal(100, session.Name!.Length);
    }

    #endregion
    
    #region Time

    [Theory]
    [InlineData("")]
    [InlineData("PB\u0000")]
    public void Empty_or_nul_comment_is_INVALID_TIME(string comment)
    {
        var ex = Assert.Throws<InvalidTimeException>(() => NewTime(comment));
        Assert.Equal(("INVALID_TIME", "comment"), (ex.ErrorCode, ex.Field));
    }

    [Fact]
    public void Comment_up_to_MaxCommentLength_and_null_removes_it()
    {
        var time = NewTime(new string('a', Time.MaxCommentLength));

        Assert.Throws<InvalidTimeException>(() => time.ChangeComment(new string('a', Time.MaxCommentLength + 1)));
        Assert.Equal(Time.MaxCommentLength, time.Comment!.Length);
        
        time.ChangeComment(null);
        Assert.Null(time.Comment);
    }
    
    [Fact]
    public void Scramble_up_to_5000_with_newlines()
    {
        var scramble = string.Join('\n', Enumerable.Repeat("R U R' U'", 500));
        Assert.Equal(scramble, NewTime(scramble: scramble).Scramble!.Movements);
        Assert.Null(NewTime().Scramble);

        var ex = Assert.Throws<InvalidTimeException>(() => NewTime(scramble: new string('R', Scramble.MaxLength + 1)));
        Assert.Equal("scrambleMovements", ex.Field);
    }
    #endregion
    
    #region User

    [Theory]
    [InlineData("")]
    [InlineData("     ")]
    [InlineData("Name\u0000")]
    public void Missing_or_empty_or_nul_user_name_is_INVALID_USER(string name)
    {
        var ex = Assert.Throws<InvalidUserException>(() => User.Create("_", name, T0));
        Assert.Equal(("INVALID_USER", "name"), (ex.ErrorCode, ex.Field));
    }

    [Fact]
    public void User_name_length_tests()
    {
        Assert.Equal(50, User.Create("_", new string('a', 50), T0).Name.Length);
        Assert.Throws<InvalidUserException>(() => User.Create("_", new string('a', 51), T0));
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("     ")]
    [InlineData("Subject\u0000")]
    public void Missing_or_empty_or_nul_user_subject_is_INVALID_USER(string subject)
    {
        var ex = Assert.Throws<InvalidUserException>(() => User.Create(subject, "NAME", T0));
        Assert.Equal(("INVALID_USER", "subject"), (ex.ErrorCode, ex.Field));
    }

    [Fact]
    public void User_subject_length_tests()
    {
        Assert.Equal(255, User.Create(new string('a', 255), "_", T0).Subject.Length);
        Assert.Throws<InvalidUserException>(() => User.Create(new string('a', 256), "_", T0));
    }
    #endregion
}