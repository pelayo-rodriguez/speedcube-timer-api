using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Repository.Persistence;
using Testcontainers.PostgreSql;

namespace SpeedCubeTimerAPI.Tests.Integration;

/// <summary>
/// Starts a new PostgreSQL 17 with Testcontainers and applies the migrations
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options);

        await db.Database.MigrateAsync();
    }
    
    public async ValueTask DisposeAsync() => await _container.DisposeAsync();
}