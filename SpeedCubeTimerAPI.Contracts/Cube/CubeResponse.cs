using SpeedCubeTimerAPI.Contracts.Enums;

namespace SpeedCubeTimerAPI.Contracts.Cube;

public sealed record CubeResponse(
    Guid Id,
    string Name,
    CubeTypeDto CubeType,
    string? CustomType,
    bool IsStickerless,
    bool IsMini,
    IReadOnlyList<string>? ColorScheme,
    string? BaseColor,
    DateTimeOffset CreatedAt);