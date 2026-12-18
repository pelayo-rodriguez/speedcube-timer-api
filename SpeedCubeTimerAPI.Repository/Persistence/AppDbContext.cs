using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;

namespace SpeedCubeTimerAPI.Repository.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Cube> Cubes => Set<Cube>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Time> Times => Set<Time>();
    public DbSet<User> Users => Set<User>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}