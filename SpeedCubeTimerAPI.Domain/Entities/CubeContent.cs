using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed record CubeContent(
    string? Name,
    CubeType CubeType,
    string? CustomType,
    bool IsStickerless,
    bool IsMini,
    CubeColorScheme? ColorScheme,
    CubeBaseColor? BaseColor);