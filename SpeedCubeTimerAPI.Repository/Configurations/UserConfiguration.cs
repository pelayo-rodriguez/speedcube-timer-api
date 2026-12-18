using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Repository.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Subject).HasMaxLength(User.MaxSubjectLength).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(User.MaxNameLength).IsRequired();

        builder.HasIndex(x => x.Subject).IsUnique();
    }
}