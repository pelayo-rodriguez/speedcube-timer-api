using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Repository.Configurations;

public sealed class TimeConfiguration : IEntityTypeConfiguration<Time>
{
    public void Configure(EntityTypeBuilder<Time> builder)
    {
        builder.ToTable("times");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Penalty).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(x => x.InspectionPenalty).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(x => x.Comment).HasMaxLength(Time.MaxCommentLength);

        // Max length comes from the domain rules
        builder.Property(x => x.Solution).HasMaxLength(WcaResultRules.MaxSolutionLength);

        builder.ComplexProperty(x => x.Scramble, scramble =>
        {
            scramble.Property(y => y.Movements)
                .HasColumnName("ScrambleMovements")
                .HasMaxLength(Scramble.MaxLength);
        });
        
        // Cascade delete if the cube is deleted
        builder.HasOne<Cube>()
            .WithMany()
            .HasForeignKey(x => x.CubeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Cascade delete if the session is deleted
        builder.HasOne<Session>()
            .WithMany()
            .HasForeignKey(x => x.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(x => new { x.SessionId, x.CreatedAt });
        builder.HasIndex(x => x.CubeId);
    }
}