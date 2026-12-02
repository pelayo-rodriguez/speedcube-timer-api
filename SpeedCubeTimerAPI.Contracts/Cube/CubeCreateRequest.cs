using SpeedCubeTimerAPI.Contracts.Enum;

namespace SpeedCubeTimerAPI.Contracts.Cube;

public sealed record CubeCreateRequest(
    string? Name,
    CubeTypeDto? CubeType,
    string? CustomType,
    bool IsStickerless,
    bool IsMini,
    IReadOnlyList<string>? ColorScheme,
    string? BaseColor);