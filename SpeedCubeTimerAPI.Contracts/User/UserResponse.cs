namespace SpeedCubeTimerAPI.Contracts.User;

public sealed record UserResponse(Guid Id, string Name, DateTimeOffset CreatedAt);