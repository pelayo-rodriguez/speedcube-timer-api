using Microsoft.VisualBasic.CompilerServices;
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
}