using System.Collections.Immutable;
using SpeedCubeTimerAPI.Domain.Exceptions;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

public sealed record CubeColorScheme
{
    public const int MinFaces = 1;
    public const int MaxFaces = 12; // Megaminx

    // 12 colors, 7 characters per color, separated by commas
    public const int MaxStoredLength = MaxFaces * 7 + (MaxFaces - 1);

    private readonly ImmutableArray<string> _faces;
    
    public IReadOnlyList<string> Faces => _faces;

    private CubeColorScheme(ImmutableArray<string> faces)
    {
        _faces = faces;
    }

    public static CubeColorScheme Create(IReadOnlyList<string>? faces)
    {
        if (faces is null || faces.Count is < MinFaces or > MaxFaces)
            throw new InvalidColorException($"Color scheme must have between {MinFaces} and {MaxFaces} colors",
                ErrorFields.ColorScheme);
        
        return faces.Any(x => !HexColor.IsValid(x)) ?
            throw new InvalidColorException($"Color scheme must have a valid hex color", ErrorFields.ColorScheme)
            : new CubeColorScheme([.. faces]);
    }

    #region EqualsAndHashCode
    public bool Equals(CubeColorScheme? other) => other is not null && _faces.SequenceEqual(other._faces);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        
        foreach (var face in _faces)
            hash.Add(face);
        return hash.ToHashCode();
    }
    #endregion
}