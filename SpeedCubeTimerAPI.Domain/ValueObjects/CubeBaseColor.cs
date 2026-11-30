using SpeedCubeTimerAPI.Domain.Exceptions;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

/// <summary>
/// Represents the base color of the cube (the plastic below the stickers)
/// </summary>
public sealed record CubeBaseColor
{
    public string Color { get; }
    
    private CubeBaseColor(string color) => Color = color;

    public static CubeBaseColor Create(string? color)
    {
        return !HexColor.IsValid(color)
            ? throw new InvalidColorException($"Base color '{color}' is invalid", ErrorFields.BaseColor)
            : new CubeBaseColor(color);
    }
}