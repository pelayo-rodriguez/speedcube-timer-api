using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Repository.Configurations;

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(Session.MaxNameLength);
        
        // WCA event as text, null is "Normal"
        builder.Property(x => x.Event).HasConversion<string>().HasMaxLength(16);
        
        // Cascade delete if we delete a cube it must delete the associated sessions
        builder.HasOne<Cube>()
            .WithMany()
            .HasForeignKey(x => x.CubeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.CubeId, x.CreatedAt });
    }
}