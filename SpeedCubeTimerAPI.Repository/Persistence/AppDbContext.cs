using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Repository.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cube> Cubes => Set<Cube>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Time> Times => Set<Time>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}