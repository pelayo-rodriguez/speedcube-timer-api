using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Contracts.Optional;

namespace SpeedCubeTimerAPI.Contracts.Cube;

public sealed record CubeUpdateRequest
{
    public Optional<string?> Name { get; init; }
    public Optional<CubeTypeDto?> CubeType { get; init; }
    public Optional<string?> CustomType { get; init; }
    public Optional<bool> IsStickerless { get; init; }
    public Optional<bool> IsMini { get; init; }
    public Optional<IReadOnlyList<string>?> ColorScheme { get; init; }
    public Optional<string?> BaseColor { get; init; }
}