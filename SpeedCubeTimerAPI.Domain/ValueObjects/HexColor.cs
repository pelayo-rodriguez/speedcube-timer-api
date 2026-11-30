using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

internal static partial class HexColor
{
    [GeneratedRegex(@"\A#[0-9a-fA-F]{6}\z", RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();

    public static bool IsValid([NotNullWhen(true)] string? color)
        => color is not null && Pattern().IsMatch(color);
}