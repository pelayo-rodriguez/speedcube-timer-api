using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Repository.Configurations;

public sealed class CubeConfiguration : IEntityTypeConfiguration<Cube>
{
    public void Configure(EntityTypeBuilder<Cube> builder)
    {
        builder.ToTable("cubes");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name).HasMaxLength(Cube.MaxNameLength).IsRequired();
        builder.Property(x => x.CubeType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.CustomType).HasMaxLength(Cube.MaxCustomTypeLength);
        
        // The colorScheme is stored as text #RRGGBB,#RRGGBB,... If we use a text[] EF mistakes it for a primitive collection...
        builder.Property(x => x.ColorScheme)
            .HasMaxLength(CubeColorScheme.MaxStoredLength)
            .HasConversion(new ValueConverter<CubeColorScheme?, string?>(
                v => v == null ? null : string.Join(',', v.Faces),
                v => v == null ? null : CubeColorScheme.Create(v.Split(','))));

        builder.Property(x => x.BaseColor)
            .HasConversion(new ValueConverter<CubeBaseColor?, string?>(
                v => v == null ? null : v.Color,
                v => v == null ? null : CubeBaseColor.Create(v)
            )).HasMaxLength(7);

        builder.HasIndex(x => x.CreatedAt);
    }
}