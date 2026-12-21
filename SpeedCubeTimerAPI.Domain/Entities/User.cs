using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed class User : Entity<Guid>
{
    public const int MaxSubjectLength = 255;
    public const int MaxNameLength = 50;
    
    public string Subject { get; private set; }
    public string Name { get; private set; }

    public static User Create(string subject, string? name, DateTimeOffset createdAt)
        => new(Guid.CreateVersion7(createdAt), ValidateSubject(subject), ValidateName(name), createdAt);
    
    // EF constructor
    private User() : base(Guid.Empty, default)
    {
        Subject = string.Empty;
        Name = string.Empty;
    }

    private User(Guid id, string subject, string name, DateTimeOffset createdAt) : base(id, createdAt)
    {
        Subject = subject;
        Name = name;
    }

    private static string ValidateName(string? name)
        => TextRules.Require(name, ErrorFields.Name, 1, MaxNameLength,
            (message, field) => new InvalidUserException(message, field), allowNull: false, allowBlank: false)!;

    private static string ValidateSubject(string? subject)
        => TextRules.Require(subject, ErrorFields.Subject, 1, MaxSubjectLength,
            (message, field) => new InvalidUserException(message, field), allowNull: false, allowBlank: false)!;
}