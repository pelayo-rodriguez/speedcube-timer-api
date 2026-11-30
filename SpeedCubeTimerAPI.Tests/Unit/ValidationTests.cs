using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class ValidationTests
{
    private static InvalidCubeException Invalid(string message, string field) => new(message, field);
    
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
}