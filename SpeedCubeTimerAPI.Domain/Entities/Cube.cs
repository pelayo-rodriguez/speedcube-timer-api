using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed class Cube : Entity<Guid>
{
    public const int MaxNameLength = 100;
    public const int MaxCustomTypeLength = 50;
    
    public string Name { get; private set; }
    public CubeType CubeType { get; private set; }
    
    // The type typed by the user if the cubeType is other
    public string? CustomType { get; private set; }
    public bool IsStickerless { get; private set; }
    public bool IsMini { get; private set; }
    public CubeColorScheme? ColorScheme { get; private set; }
    public CubeBaseColor? BaseColor { get; private set; }
    
    private static InvalidCubeException Invalid(string message, string field) => new (message, field);

    /* Only for EntityFramework, it can't call the constructor with the cube content, so it creates the cube with
     * this one and then fills the properties from the row
     */
    private Cube() : base(Guid.Empty, default)
    {
        Name = "";
    }

    private Cube(Guid id, CubeContent content, DateTimeOffset createdAt) : base(id, createdAt)
    {
        Name = content.Name!;
        CubeType = content.CubeType;
        CustomType = content.CustomType;
        IsStickerless = content.IsStickerless;
        IsMini = content.IsMini;
        ColorScheme = content.ColorScheme;
        BaseColor = content.BaseColor;
    }

    public static Cube Create(CubeContent content, DateTimeOffset createdAt)
        => new(Guid.CreateVersion7(createdAt), ValidateContent(content), createdAt);
    
    public CubeContent Content => new(Name, CubeType, CustomType, IsStickerless, IsMini, ColorScheme, BaseColor);

    public void UpdateContent(CubeContent content)
    {
        var valid = ValidateContent(content);

        Name = valid.Name!;
        CubeType = valid.CubeType;
        CustomType = valid.CustomType;
        IsStickerless = valid.IsStickerless;
        IsMini = valid.IsMini;
        ColorScheme = valid.ColorScheme;
        BaseColor = valid.BaseColor;
    }
    
    public static CubeContent ValidateContent(CubeContent content)
    {
        ValidateName(content.Name);
        ValidateCustomType(content.CubeType, content.CustomType);
        return content;
    }
    
    private static void ValidateName(string? name)
        => TextRules.Require(name, ErrorFields.Name, 1, MaxNameLength, Invalid, allowNull: false, allowBlank: false);

    private static void ValidateCustomType(CubeType cubeType, string? customType)
    {
        if (customType is null)
            return;

        if (cubeType != CubeType.Other)
            throw new InvalidCubeException("CustomType is only allowed when the cube type is other", ErrorFields.CustomType);
        
        TextRules.Require(customType, ErrorFields.CustomType, 1, MaxCustomTypeLength, Invalid, allowBlank: false, allowNull: false);
    }
}